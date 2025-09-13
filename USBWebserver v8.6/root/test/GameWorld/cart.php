<?php
session_start();

// Check if the button to empty the cart is clicked
if(isset($_POST['empty-cart'])) {
    // Clear the shopping cart session variable
    $_SESSION['shopping-cart'] = [];
}

// Include necessary functions for database operations
include("function.php");
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="css/index.css">
    <title>Shopping Cart</title>
</head>
<body>
<nav class="nav">
        <?php
        shownav();
        ?>
    </nav>
    
    <main class="main">
    <h1>Shopping Cart</h1>
    <?php
        // Check if the shopping cart session variable exists and is not empty
        if(isset($_SESSION['shopping-cart']) && !empty($_SESSION['shopping-cart'])) {
            // Loop through each item in the shopping cart
            foreach($_SESSION['shopping-cart'] as $productId => $numItem) {
                // Retrieve information about the game from the database based on the product ID
                $game = getGame($productId);
                
                // Output the details of the game
                if(!empty($game)) {
                    // Output game image
                    echo '<img src="' . $game['link'] . '" alt="' . $game['title-game'] . '" width="100"> ';
                    // Output other details
                    echo "Title: " . $game['title-game'] . ", Quantity: $numItem <br>";
                    // Output additional information if needed
                }
            }
        } else {
            // If the shopping cart is empty or not set, display a message
            echo "Your shopping cart is empty.";
        }
        ?>
        <!-- Button to empty the cart -->
        <form method="post">
            <button type="submit" name="empty-cart">Empty Cart</button>
        </form>
    </main>
</body>
</html>