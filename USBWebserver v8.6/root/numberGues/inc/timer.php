<?php
session_start();
header('Content-Type: application/json');

if (!isset($_SESSION['startTime']) || !isset($_SESSION['timeLimit'])) {
    echo json_encode(['error' => 'Timer not set']);
    exit;
}

$passedTime = time() - $_SESSION['startTime'];
$timeLeft   = $_SESSION['timeLimit'] - $passedTime;
if ($timeLeft < 0) {
    $timeLeft = 0;
}

echo json_encode([
    'passedTime' => $passedTime,
    'timeLeft'   => $timeLeft
]);
