<?php
define('DB_SERVER', 'localhost');
define('DB_USERNAME', 'root');  
define('DB_PASSWORD', 'usbw');
define('DB_DATABASE', 'memory');

function getDbConnection() {
    $conn = new mysqli(DB_SERVER, DB_USERNAME, DB_PASSWORD, DB_DATABASE);
    test();
    if ($conn->connect_error) {
        die("Connection failed: " . $conn->connect_error);
    }
    return $conn;
}

function saveScoreToDatabase($playerName, $numberTries, $duration) {
    $conn = getDbConnection();

    $stmt = $conn->prepare("INSERT INTO high_scores (player_name, numberTries, duration) VALUES (?, ?, ?)");
    $stmt->bind_param("sii", $playerName, $numberTries,  $duration);
    
    $stmt->execute();
    
    $stmt->close();
    $conn->close();
}

function generateCards(){
    $cards = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
    $cardsTotal = array_merge($cards, $cards);
    shuffle($cardsTotal);
    for ($x = 0; $x < count($cardsTotal); $x++)
    {
        ?>
            <div class="cards" data-value="<?php echo $cardsTotal[$x]; ?>">hello</div>
        <?php
    }
    
}

function test(){
    ?>
    <script>
    console.log("ssss");
    </script>
    <?php
}
