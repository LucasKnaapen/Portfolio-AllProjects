<?php
include("function.php");
 db_connect();
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Document</title>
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
            showAbout();
        ?>
    </main>
</body>
</html>