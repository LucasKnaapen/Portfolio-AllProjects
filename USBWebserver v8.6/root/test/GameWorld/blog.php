<?php
session_start();
include("function.php");
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="css/index.css">
    <title>Document</title>
</head>
<body>
    <nav class="nav">
        <?php
        shownav();
        ?>
    </nav>
<main class="main">
    <?php
    blog();
    ?>
    <?php if (isset($_SESSION["loggedin"]) && $_SESSION["loggedin"] === true) { ?>
        <div class="form">
            <h2>Create a New Blog Post</h2>
            <form id="blogForm" action="blog.php" method="post" >
                <label for="title">Title:</label><br>
                <input type="text" id="title" name="title" required><br>
            
                <label for="author">Author:</label><br>
                <input type="text" id="author" name="author" required><br>
            
                <label for="date">Date:</label><br>
                <input type="date" id="date" name="date" required><br>
            
                <label for="category">Category:</label><br>
                <select id="category" name="category" required>
                    <option value="">Select category</option>
                    <option value="newproducts">new products</option>
                    <option value="gamereviews">game reviews</option>
                    <option value="consolereviews">console reviews</option>
                <!-- Add more categories as needed -->
                </select><br>
            
                <label for="post">Post:</label><br>
                <textarea id="post" name="post" rows="4" required></textarea><br>
            
                <input type="submit" id="submit" value="Submit">
            </form>

            
        </div>
    <?php } 
    if (isset($_GET['id'])) {
        showblogs($_GET['id']); // Show a specific blog post
    } else {
        showblog(); // Show all blog posts
    }
    ?>
</main>
</body>
</html>
