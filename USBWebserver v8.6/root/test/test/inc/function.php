<?php
function ShowSettings(){
?>
<h3>Guess the numer : basic</h3>
<form action="<?php echo getCurrenUrl(); ?>" method="post">
<input type="text">
<input type="text">
<input type="number">
<input type="number">
</form>
<?php
}

function ShowGame(){
    ?>
    <h2>Settings</h2>
    <dl>
        <dt>Player : <?php echo $_SESSION['playerName']; ?></dt>
        <dt>Minimum : <?php echo $_SESSION['minRand']; ?></dt>
        <dt>Maximum : <?php echo $_SESSION['MaxRand']; ?></dt>
    </dl>
    <form action="<?php echo getCurrenUrl(); ?>" method="post">
         <input type="number" name="myGuess" class="form-control" min="<?php echo $_SESSION['minRand']; ?>"
          max="<?php echo $_SESSION['maxRand']; ?>" autofocus/>
          
         <button type="submit" name = "game" class = "btn btn-succes">Make your guess</button>
    </form>
    <?php
}

function showReset(){
    ?>
    <form action="<?php echo getCurrenUrl();?>" method="post">
        <button type = "submit" name = "reset" class= "btn btn-danger">Reset the game</button>
    </form>
    <?php
}

function getCurrenUrl(){
    $currentUrl = (isset($_SERVER['HTTPS']) && $_SERVER['HTTPS'] === 'on' ? "https" : "http") . "://" . $_SERVER
    ["HTTP_HOST"] . $_SERVER["REQUIST_URI"];
    return $currentUrl;
}

function reload($location = false){
    if ($location)
    {
        header("location:" . getCurrenUrl());
        exit;
    }
    header("location:" . getCurrenUrl());
    exit;
}

function init() {
    if(!isset($_SESSION['gameStarted'])) {
        $_SESSION['gameStarted'] = false;
    }
    if(!isset($_SESSION['gamefinished'])) {
        $_SESSION['gamefinished'] = false;
    }
    if(!isset($_SESSION['startTime'])) {
        $_SESSION['startTime'] = time();
    }
    if(!isset($_SESSION['endTime'])) {
        $_SESSION['endTime'] = 0;
    }
    if(!isset($_SESSION['lastGuessTime'])) {
        $_SESSION['lastGuessTime'] = 0;
    }
    if(!isset($_SESSION['passedTime'])) {
        $_SESSION['passedTime'] = 0;
    }
    if(!isset($_SESSION['secretNumber'])) {
        $_SESSION['secretNumber'] = false;
    }
    if(!isset($_SESSION['myGuesses'])) {
        $_SESSION['myGuesses'] = [];
    }
    if(!isset($_SESSION['message'])) {
        $_SESSION['message'] = '';
    }
}


function handlePost(){
    if($_SERVER['REQUEST_METHOD'] == "POST")
    {
        if(isset($_POST['settings']))
        {
        handleSettings();
        }
        if(isset($_POST['game']))
        {
        handleGame();
        }
        if(isset($_POST['reset']))
        {
        handleReset();
        }
        if(isset($_POST['save']))
        {
        //handleSave();
        }
    }    
}

function handleSettings(){
    $_SESSION['gameStarted'] = true;
    $_SESSION['startTime']   = time();
    $_SESSION['gameStarted'] = time();

    $_SESSION['playerName'] = $_POST['playerName'];
    $_SESSION['minRand'] = $_POST['minRand'];
    $_SESSION['maxRand'] = $_POST['maxRand'];

    $_SESSION['secretNumber'] = rand($_SESSION['minRand'], $_SESSION['maxRand']);

    reload();

    exit;
}

function handleGame(){
    $guess = isset($_POST['myGuess']) ? $_POST['myGuess'] : null;
    
    if (!is_numeric(($guess)))
    {
        $_SESSION['message'] = "<h3 class='alert alert-danger'>Please enter a valid number.</h3>";
        reload();
        exit;
    }
    if ($_POST['myGuess'] == $_SESSION['secretNumber'])
    {

    }
    if ($_POST['myGuess'] > $_SESSION['secretNumber'])
    {

    }
    if ($_POST['myGuess'] < $_SESSION['secretNumber'])
    {
        $_SESSION['message'] = "<h3 clas= 'alert alert-warning'>Too Low</h3>";
    }

    reload(getCurrenUrl());
    exit;
}

function handleReset(){
    session_destroy();
    reload();
    exit;
}