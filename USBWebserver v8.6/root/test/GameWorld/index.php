<?php
include("function.php");
 db_connect();
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Home page</title>
    <link rel="stylesheet" href="css/index.css">
</head>
<body>
    <nav class="nav">
        <?php
        shownav();
        ?>
    </nav>

    <main class="main">
        <div class="banner">
            <h1>welcome to GameWorld</h1>
            <p>all the best games for sale</p>
        </div>

        <div id = "linkPLatform">
            <?php
            showPlatformGames();
            ?>
        </div>
    </main>
</body>
</html>