<?php
define('DB_SERVER', 'localhost');
define('DB_USERNAME', 'root');  
define('DB_PASSWORD', 'usbw');
define('DB_DATABASE', 'number_guess');

function getDbConnection() {
    $conn = new mysqli(DB_SERVER, DB_USERNAME, DB_PASSWORD, DB_DATABASE);
    
    if ($conn->connect_error) {
        die("Connection failed: " . $conn->connect_error);
    }
    return $conn;
}

function saveScoreToDatabase($playerName, $numberTries, $maxTries, $duration, $timeLimit) {
    $conn = getDbConnection();

    $stmt = $conn->prepare("INSERT INTO scores (playerName, numberTries, maxTries, duration, time_limit) VALUES (?, ?, ?, ?, ?)");
    $stmt->bind_param("sisii", $playerName, $numberTries, $maxTries, $duration, $timeLimit);
    
    $stmt->execute();
    
    $stmt->close();
    $conn->close();
}


function displayScoreboard() {
    $conn = getDbConnection();
    
    $sql = "SELECT player_name, score, win, date FROM scores ORDER BY date DESC LIMIT 10"; // Get top 10 players
    $result = $conn->query($sql);
    
    if ($result->num_rows > 0) {
        echo "<h3>Leaderboard</h3>";
        echo "<table class='table table-bordered'>
                <thead>
                    <tr>
                        <th>Player Name</th>
                        <th>Score (Tries Used)</th>
                        <th>Win</th>
                        <th>Date</th>
                    </tr>
                </thead>
                <tbody>";
        
        while ($row = $result->fetch_assoc()) {
            $win = $row['win'] ? 'Yes' : 'No';
            echo "<tr>
                    <td>{$row['player_name']}</td>
                    <td>{$row['score']}</td>
                    <td>{$win}</td>
                    <td>{$row['date']}</td>
                  </tr>";
        }
        
        echo "</tbody></table>";
    } else {
        echo "<p>No scores recorded yet!</p>";
    }
    
    $conn->close();
}

function ShowSettings(){
    ?>
    <h3>Guess the number: basic</h3>
    <form action="<?php echo getCurrenUrl(); ?>" method="post">
        <div class="form-group">
            <label>Player Name:</label>
            <input type="text" name="playerName" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Minimum Number:</label>
            <input type="number" name="minRand" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Maximum Number:</label>
            <input type="number" name="maxRand" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Max Tries:</label>
            <input type="number" name="maxTries" class="form-control" required min="1">
        </div>
        <div class="form-group">
            <label>Time Limit (in seconds):</label>
            <input type="number" name="timeLimit" required>
        </div>
        <button type="submit" name="settings" class="btn btn-primary">Start Game</button>
    </form>
    <?php
}

function ShowGame(){
    ?>
    <h2>Game Settings</h2>
    <dl>
        <dt>Player:</dt><dd><?php echo $_SESSION['playerName']; ?></dd>
        <dt>Minimum:</dt><dd><?php echo $_SESSION['minRand']; ?></dd>
        <dt>Maximum:</dt><dd><?php echo $_SESSION['maxRand']; ?></dd>
        <dt>Tries Left:</dt><dd><?php echo $_SESSION['triesLeft']; ?></dd>
        <div id="timer" style="font-size: 1.5em; margin-bottom: 20px;"></div>
    </dl>
    <form action="<?php echo getCurrenUrl(); ?>" method="post">
         <div class="form-group">
           <input type="number" name="myGuess" class="form-control" min="<?php echo $_SESSION['minRand']; ?>"
            max="<?php echo $_SESSION['maxRand']; ?>" autofocus required/>
         </div>
         <button type="submit" name="game" class="btn btn-success">Make your guess</button>
    </form>
    <?php
}

function showReset(){
    ?>
    <form action="<?php echo getCurrenUrl();?>" method="post" class="mt-3">
        <button type="submit" name="reset" class="btn btn-danger">Reset the game</button>
    </form>
    <?php
}

function getCurrenUrl(){
    $currentUrl = (isset($_SERVER['HTTPS']) && $_SERVER['HTTPS'] === 'on' ? "https" : "http")
      . "://" . $_SERVER["HTTP_HOST"] . $_SERVER["REQUEST_URI"];
    return $currentUrl;
}

function reload(){
    header("Location: " . getCurrenUrl());
    exit;
}

function init() {
    if (!isset($_SESSION['gameStarted'])) {
        $_SESSION['gameStarted'] = false;
    }
    if (!isset($_SESSION['gameFinished'])) {
        $_SESSION['gameFinished'] = false;
    }
    if (!isset($_SESSION['startTime'])) {
        $_SESSION['startTime'] = time();
    }
    if (!isset($_SESSION['endTime'])) {
        $_SESSION['endTime'] = 0;
    }
    if (!isset($_SESSION['lastGuessTime'])) {
        $_SESSION['lastGuessTime'] = 0;
    }
    if (!isset($_SESSION['passedTime'])) {
        $_SESSION['passedTime'] = 0;
    }
    if (!isset($_SESSION['secretNumber'])) {
        $_SESSION['secretNumber'] = false;
    }
    if (!isset($_SESSION['myGuesses'])) {
        $_SESSION['myGuesses'] = [];
    }
    if (!isset($_SESSION['message'])) {
        $_SESSION['message'] = '';
    }
    if (!isset($_SESSION['triesLeft'])) 
    {
    $_SESSION['triesLeft'] = 0;
    }
}

function handlePost(){
    if ($_SERVER['REQUEST_METHOD'] == "POST") {
        if (isset($_POST['settings'])) {
            handleSettings();
        }
        if (isset($_POST['game'])) {
            handleGame();
        }
        if (isset($_POST['reset'])) {
            handleReset();
        }
    }    
}

function handleSettings(){
    $_SESSION['gameStarted'] = true;
    $_SESSION['startTime']   = time();

    $_SESSION['playerName'] = $_POST['playerName'];
    $_SESSION['minRand'] = (int) $_POST['minRand'];
    $_SESSION['maxRand'] = (int) $_POST['maxRand'];
    $_SESSION['maxTries'] = (int) $_POST['maxTries'];
    $_SESSION['triesLeft'] = $_SESSION['maxTries'];
    $_SESSION['timeLimit']  = (int) $_POST['timeLimit'];

    $_SESSION['secretNumber'] = rand($_SESSION['minRand'], $_SESSION['maxRand']);

    reload();
}

function handleGame(){
    $guess = isset($_POST['myGuess']) ? (int) $_POST['myGuess'] : null;
    
    if (!is_numeric($guess)) {
        $_SESSION['message'] = "<h3 class='alert alert-danger'>Please enter a valid number.</h3>";
        reload();
    }
    
    $_SESSION['myGuesses'][] = $guess;
    $_SESSION['triesLeft']--;

    // Check if the guess is correct
    if ($guess == $_SESSION['secretNumber']) {
        $_SESSION['message'] = "<h3 class='alert alert-success'>Congratulations! You guessed the number!</h3>";
        $_SESSION['gameFinished'] = true;
    } elseif ($guess > $_SESSION['secretNumber']) {
        $_SESSION['message'] = "<h3 class='alert alert-warning'>Too High</h3>";
    } else {
        $_SESSION['message'] = "<h3 class='alert alert-warning'>Too Low</h3>";
    }
    
    // If the player runs out of tries, end the game
    if ($_SESSION['triesLeft'] <= 0) {
        $_SESSION['message'] = "<h3 class='alert alert-danger'>Out of tries! The number was: " . $_SESSION['secretNumber'] . "</h3>";
        $_SESSION['gameFinished'] = true;
    }

    // Calculate duration (time passed from start to finish)
    $duration = time() - $_SESSION['startTime'];
    $timeLimit = $_SESSION['timeLimit'];

    // Save score to the database, including duration and time limit
    if ($_SESSION['gameFinished']) {
        saveScoreToDatabase(
            $_SESSION['playerName'], 
            $_SESSION['triesLeft'], 
            $_SESSION['maxTries'], 
            $duration, 
            $timeLimit
        );
        displayScoreboard();
    }

    reload();
}


function handleReset(){
    session_destroy();
    session_start();
    init();
    reload();
}