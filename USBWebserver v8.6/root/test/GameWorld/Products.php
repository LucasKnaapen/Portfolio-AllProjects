<?php
include("function.php");
 db_connect();
 ?>
 <!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>games</title>
    <link rel="stylesheet" href="css/index.css">
</head>
<body>
    <nav class="nav">
        <?php
        shownav();
        ?>
    </nav>
    <main class="main">
    <?php
        // Check if game ID is provided in the URL
        if(isset($_GET['id']))
        {
            // Display details of a single game
            showGame($_GET['id']);
        }
        else
        {
            // Display list of games
            showGames();
        }
        ?>
    </main>
</body>
</html>