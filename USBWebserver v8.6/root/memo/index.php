<?php
include 'function.php'; 

?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="index.css">
    <title>memory</title>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="index.js"></script>
</head>
<body>
<div id="timer">00:00:00</div>
<div id="clickCounter">Clicks: 0</div>
<button id="resetButton">Reset Game</button>
<div id="endGameNotification" class="hidden">
    <p>You have found all pairs within <span id="finalTime"></span> and <span id="finalClicks"></span> clicks!</p>
    <button id="playAgainButton">Play Again</button>
</div>
<div id="scoreForm" class="hidden">
    <input type="text" id="playerName" placeholder="Enter your name" />
    <button id="submitScoreButton">Submit Score</button>
</div>

    <div id = "cardGrid">
    <?php
        generateCards();
    ?>
    </div>

    <script>    
        initializeGame();
    </script>
</body>
</html>