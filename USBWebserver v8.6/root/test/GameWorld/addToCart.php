<?php
// Start the session
session_start();

// Initialize shopping cart session variable if not set
if (!isset($_SESSION['shopping-cart'])) {
    $_SESSION['shopping-cart'] = [];
}

// Check if the form is submitted via POST method
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    // Add the product and quantity to the shopping cart session variable
    $_SESSION['shopping-cart'][$_POST["productId"]] = $_POST["numItem"];
}

// Redirect to the cart page
header("location: cart.php");
exit;