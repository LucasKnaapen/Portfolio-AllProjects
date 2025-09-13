<?php
function db_connect()
{
    $servername = "localhost";
    $username = "root";
    $password = "usbw";
    $dbname = "GameWorld";

    // Create connection
    $conn = new mysqli($servername, $username, $password, $dbname);

    // Check connection
    if ($conn->connect_error) {
        die("Connection failed: " . $conn->connect_error);
    }
    // Return the connection object
    return $conn;
}

function getNavigation()
{
    // connect to DB
    $conn = db_connect();
 
    // the query to be executed
    $sql = "SELECT * FROM nav";
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $navigation = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $navigation = array(); // Initialize as an empty array if no results
    }
 
    return $navigation;
}

function getGames($platform = false)
{
    // connect to DB
    $conn = db_connect();
 
    if($platform == false)
    {
        // the query to be executed
        $sql = "SELECT * FROM games";
    }
    else
    {
        // the query to be executed
        $sql = "SELECT * FROM games WHERE platform = '" . $platform ."'";
    }
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $games = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $games = array(); // Initialize as an empty array if no results
    }


    return $games;
}

function getAbout()
{
    // connect to DB
    $conn = db_connect();

        // the query to be executed
        $sql = "SELECT * FROM about_us";    
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $about = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $about = array(); // Initialize as an empty array if no results
    }


    return $about;
}

function getLinkPlatform()
{
    // connect to DB
    $conn = db_connect();
 
    // the query to be executed
    $sql = "SELECT * FROM `link-platform`";
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $navigation = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $navigation = array(); // Initialize as an empty array if no results
    }
 
    return $navigation;
}

function shownav()
{
    // Get navigation items
    $navigationItems = getNavigation();

    // Check if there are any navigation items
    if (empty($navigationItems)) {
        echo "No navigation items found.";
        return;
    }

    // Loop through navigation items and display them
    foreach ($navigationItems as $item):
        // Check if the keys "nav" and "label" exist in the current item
        if (isset($item['nav']) && isset($item['label'])) {
            ?>
            <a href="<?php echo $item['nav']; ?>"><?php echo $item['label']; ?></a>
            <?php
        } else {
            echo "Missing 'nav' or 'label' key for a navigation item.";
        }
    endforeach;
}

function showAbout()
{
    // Get about information from the database
    $about = getAbout();

    // Check if there are any about information
    if (empty($about)) {
        echo "No information found.";
        return;
    }
    // Loop through about information and display it
    foreach ($about as $info) {
        echo '<div class="blog-item">';
        echo '<h2>' . $info['shop_name'] . '</h2>';
        echo '<p>' . $info['info'] . '</p>';
        echo '<p><strong>Address:</strong> ' . $info['address'] . '</p>';
        echo '<p><strong>Phone:</strong> ' . $info['phone_number'] . '</p>';
        echo '<p><strong>Email:</strong> ' . $info['email'] . '</p>';
        echo '</div>';
    }
}

function showGames()
{
    if(isset($_GET['platform']))
    {
        // Get games of given platform only
        $gameItems = getGames($_GET['platform']);
    }
    else
    {
        // Get all games
        $gameItems = getGames();
    }

    // Check if there are any navigation items
    if (empty($gameItems)) {
        echo "No navigation items found.";
        return;
    }

    // Loop through navigation items and display them
    foreach ($gameItems as $item):
        // Check if the keys "link", "title", and "price" exist in the current item
        if (isset($item['link'], $item['title-game'], $item['price'])) {
            ?>
                <div class="game-item">
                <a href="products.php?id=<?php echo $item['id'];?>"> <!-- Link to product.php with game ID -->
                    <img src="<?php echo $item['link'];?>" alt="">
                    <!-- <div class="details"> -->
                        <p class="title"><?php echo $item['title-game'];?></p>
                        <p class="price"><?php echo $item['price'];?></p>
                    <!-- </div> -->
                </a>
                </div>
            <?php
        } else {
            echo "Missing 'link', 'title', or 'price' key for a game item.";
        }
    endforeach;
}

function showPlatformGames()
{
    // Get navigation items
    $PlatformGames = getLinkPlatform();

    // Check if there are any navigation items
    if (empty($PlatformGames)) {
        echo "No navigation items found.";
        return;
    }

    echo '<div class="PlatformFilter">';
    // Loop through navigation items and display them
    foreach ($PlatformGames as $item) {
        // Check if the keys "link" and "label" exist in the current item
        if (isset($item['link']) && isset($item['label'])) {
            echo '<a href="' . $item['link'] . '"><img src="' . $item['image'] . '" alt=""></a>';
            
        } else {
            echo '<span class="error">Missing "link" or "label" key for a navigation item.</span>';
        }
    }
    echo '</div>';
}

function getGame($gameId)
{
    // connect to DB
    $conn = db_connect();
 
        // the query to be executed
        $sql = "SELECT * FROM games WHERE id = " . $gameId;
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $game = $resource->fetch_assoc();
    } else {
        $game = array(); // Initialize as an empty array if no results
    }

    return $game;
}

function showGame($gameId)
{
    // Get game information based on the provided game ID
    $game = getGame($gameId);

    // Display game details
    ?>
    <div class="game-details">
        <div class="game-info">
            <h3><?php echo $game['title-game']; ?></h3>
            <img src="<?php echo $game["link"] ?>" alt="">
            <p><?php echo $game["description"] ?></p>
            <h4><?php echo $game["price"] ?></h4>
        </div>
        <!-- Order form for adding the game to the cart -->
        <div class="order-form">
            <form action="addtocart.php" method="POST">
                <input type="number" name="numItem" required>
                <input type="hidden" name="productId" value="<?php echo $game['id'] ?>" />
                <input type="submit" value="Order">
            </form>
        </div>
    </div>
    <?php
}

function blog()
{
    // Check if the form is submitted
    if ($_SERVER["REQUEST_METHOD"] == "POST") {
        // Check if all form fields are set and not empty
        if (isset($_POST['title'], $_POST['author'], $_POST['date'], $_POST['category'], $_POST['post']) && 
            !empty($_POST['title']) && !empty($_POST['author']) && !empty($_POST['date']) && 
            !empty($_POST['category']) && !empty($_POST['post'])) {

            // Get form data
            $title = $_POST['title'];
            $author = $_POST['author'];
            $date = $_POST['date'];
            $category = $_POST['category'];
            $post = $_POST['post'];

            // Connect to the database
            $conn = db_connect();

            // Prepare SQL statement to insert form data into the database
            $sql = "INSERT INTO blog (title, author, date, categories, post) VALUES (?, ?, ?, ?, ?)";
            $stmt = $conn->prepare($sql);

            // Bind parameters and execute the statement
            $stmt->bind_param("sssss", $title, $author, $date, $category, $post);
            $stmt->execute();

            // Close the statement and connection
            $stmt->close();
            $conn->close();

            // Redirect to a success page or perform any other action after successful insertion
            header("Location: blog.php");
            exit();
        } else {
            // Redirect or show error message if any required field is missing
            header("Location: blog.php");
            exit();
        }
    }

}

function getblog($categories = false)
{
    // connect to DB
    $conn = db_connect();
 
    if($categories == false)
    {
        // the query to be executed
        $sql = "SELECT * FROM blog ORDER BY date DESC";
    }
    else
    {
        // the query to be executed
        $sql = "SELECT * FROM blog WHERE categories = '" . $categories ."' ORDER BY date DESC";
    }
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $blog = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $blog = array(); // Initialize as an empty array if no results
    }

    return $blog;
}

function showblog()
{
    $categories = isset($_GET['categories']) ? $_GET['categories'] : false;

    if($categories)
    {
        // Get blogs of the selected category only
        $blogItems = getblog($categories);
    }
    else
    {
        // Get all blogs if no category is selected
        $blogItems = getblog();
    }

    // Check if there are any blog items
    if (empty($blogItems)) {
        echo "No blogs found.";
        return;
    }

    // Loop through blog items and display them
    foreach ($blogItems as $bitem):
        ?>
        <article class="blog-item">
            <p class="title-blog"><?php echo $bitem['title']; ?></p>
            <p class="author-blog"><?php echo $bitem['author']; ?></p>
            <p class="date-blog"><?php echo $bitem['date']; ?></p>
            <p class="blog-post"><?php echo $bitem['post']; ?></p>

        <?php
        if (isset($bitem['id'])) {
        ?>
            <div class="">
                <a href="blogdetail.php?id=<?php echo $bitem['id']; ?>"> <!-- Link to product.php with game ID -->
                    <p class="Read">read more</p>
                </a>
            </div>
            <?php
        } else {
            echo "Missing 'id', 'title-game', or 'price' key for a game item.";
        }
        ?>
        </article>

        <?php
    endforeach;
}

function showblogs($blogid)
{ 
    $blog = getblogs($blogid);
    ?>
    <article class="blog-item">
            <p class="title-blog"><?php echo $blog['title']; ?></p>
            <p class="author-blog"><?php echo $blog['author']; ?></p>
            <p class="date-blog"><?php echo $blog['date']; ?></p>
            <p class="blog-post"><?php echo $blog['post']; ?></p>          
    </article>
    
    <?php
    $comments = getComments($blogid);

    // Check if there are comments
    if (!empty($comments)) {
        // Iterate through the comments array
        foreach ($comments as $comment) {
            // Display each comment
            echo '<div class="comment">';
            echo '<p class="comment-author">' . $comment['author'] . ':</p>';
            echo '<p class="comment-text">' . $comment['comment'] . '</p>';
            echo '</div>';
        }
    } else {
        // Display a message if there are no comments
        echo "<p class='NoComments'>No comments yet.</p>";
    }
}

function getblogs($blogid)
{
    // connect to DB
    $conn = db_connect();
 
    // the query to be executed
    $sql = "SELECT * FROM blog WHERE id = " . $blogid;
 
    // execute
    $resource = $conn->query($sql) or die($conn->error);
 
    // Check if there are results
    if ($resource->num_rows > 0) {
        $blog = $resource->fetch_assoc();
    } else {
        $blog = array(); // Initialize as an empty array if no results
    }

    return $blog;
}

function getComments($blogId) 
{
    // Connect to the database
    $conn = db_connect();
    
    // Prepare SQL statement to retrieve comments for the specified blog post
    $sql = "SELECT * FROM comments WHERE blog_id = ?";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param("i", $blogId);
    $stmt->execute();
    
    // Get the result
    $result = $stmt->get_result();
    
    // Fetch comments as an associative array
    $comments = $result->fetch_all(MYSQLI_ASSOC);
    
    // Close statement and connection
    $stmt->close();
    $conn->close();
    
    return $comments;
}