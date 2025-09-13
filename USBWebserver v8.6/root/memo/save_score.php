<?php
include 'function.php';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $playerName = $_POST['playerName'];
    $numberTries = $_POST['numberTries'];
    $duration = $_POST['duration'];
    
    // Aannames: maxTries en timeLimit zijn niet verplicht, geef dummy data als je ze niet hebt
    $maxTries = 0;      // of een realistisch getal
    $timeLimit = 0;     // of een realistisch getal

    // Save to database
    saveScoreToDatabase($playerName, $numberTries, $maxTries, $duration, $timeLimit);
    
    echo "Score saved successfully!";
}
?>
