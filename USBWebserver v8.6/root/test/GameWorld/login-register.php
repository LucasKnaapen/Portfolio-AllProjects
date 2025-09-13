<?php
include("function.php");
 db_connect();

 // Start session
session_start();

 // Logout functionality
if(isset($_POST["logout"])) {
    // Unset all of the session variables
    $_SESSION = array();

    // Destroy the session
    session_destroy();
}
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Login/Register</title>
    <link rel="stylesheet" href="css/index.css">
</head>
<body>
<nav class="nav">
        <?php
         shownav();
        ?>
    </nav>
    <main class="main">
        <h2>Register</h2>
        <form action="register.php" method="post">
            <label for="username">Username:</label><br>
            <input type="text" id="username" name="username" required><br>
            <label for="password">Password:</label><br>
            <input type="password" id="password" name="password" required><br><br>
            <input type="submit" value="Register">
        </form>

        <h2>Login</h2>
        <form action="login.php" method="post">
            <label for="login_username">Username:</label><br>
            <input type="text" id="login_username" name="login_username" required><br>
            <label for="login_password">Password:</label><br>
            <input type="password" id="login_password" name="login_password" required><br><br>
            <input type="submit" value="Login">
        </form>
        <form action="" method="post">
            <input type="submit" name="logout" value="Logout">
        </form>
    </main>
</body>
</html>
