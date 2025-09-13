<?php
session_start();

// Check if the form is submitted via POST method
if ($_SERVER["REQUEST_METHOD"] == "POST") {

    $servername = "localhost";
    $username = "root";
    $password = "";
    $dbname = "GameWorld";

    // Create a new database connection
    $conn = new mysqli($servername, $username, $password, $dbname);

    // Check if the connection is successful
    if ($conn->connect_error) {
        // If connection fails, terminate and display an error message
        die("Connection failed: " . $conn->connect_error);
    }

    // Retrieve username and password from the login form
    $login_username = $_POST["login_username"];
    $login_password = $_POST["login_password"];

    // SQL query to select user with the given username
    $sql = "SELECT * FROM users WHERE username='$login_username'";
    $result = $conn->query($sql);

    // Check if a user with the given username exists
    if ($result->num_rows == 1) {
        $row = $result->fetch_assoc();

        // Check if the entered password matches the stored password
        if ($login_password === $row["password"]) {
            // Set $_SESSION["loggedin"] to true to indicate the user is logged in
            $_SESSION["loggedin"] = true;
            // Optionally store the username in session
            $_SESSION["username"] = $login_username;
            
            // Display welcome message and options
            echo "Welcome back, " . $login_username . "!<br>";
            echo "Do you want to download our application?<br>";
            echo "<a href='dowload.php'>Yes</a> | <a href='login-register.php'>No</a>";      
        } else {
            // If password doesn't match, display an error message
            echo "Invalid password.";
        }
    } else {
        // If no user found with the given username, display an error message
        echo "User not found.";
    }

    // Close the database connection
    $conn->close();
}
?>
