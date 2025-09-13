<?php 
    include("function.php");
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
    if(isset($_GET['id']))
    {
    // Display individual blog post if 'id' parameter is set
    showBlogs($_GET['id']);
    ?>
    <form class="commentform" action="blog.php?id=" method="post">
        <input type="hidden" name="blog_id" value="<?php echo $blog['id']; ?>">
        <label for="author">Name:</label><br>
        <input type="text" id="author" name="author" required><br>
        <label for="comment">Comment:</label><br>
        <textarea id="comment" name="comment" rows="4" required></textarea><br>
        <input type="submit" value="Submit">
    </form>
    <?Php
    }
    ?>
</main>
</body>
</html>
