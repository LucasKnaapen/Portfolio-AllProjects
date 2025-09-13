<?php
include 'inc/function.php';

session_start();
init(); 
handlePost(); 

session_write_close(); 
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Guess the Number</title>
    <link rel="stylesheet" href="css/index.css">
  <script src="js/main.js" defer></script>

</head>
<body>
<div class="container mt-5">
    <?php
    // Display any feedback messages
    if ($_SESSION['message'] !== '') {
        echo $_SESSION['message'];
        $_SESSION['message'] = '';
    }


if (!isset($_SESSION['gameStarted']) || $_SESSION['gameStarted'] === false) {
    ShowSettings(); 
} else {
    ShowGame(); 
    showReset(); 
}
?>
<div id="timer" style="font-size: 1.5em; margin-top: 20px;"></div>
</body>
</html>
