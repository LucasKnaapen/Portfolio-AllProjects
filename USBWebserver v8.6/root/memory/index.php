<?php
include("DataBase.php");
$Scores = GetScores();

$PlayingFieldDimensions = isset($_POST['gridDimensions']) ? (int)$_POST['gridDimensions'] : 0;
$totalPairs = 0;
$cards = [];

if ($PlayingFieldDimensions > 1) {
    $totalCards = $PlayingFieldDimensions * $PlayingFieldDimensions;
    if ($totalCards % 2 == 0) {
        $totalPairs = $totalCards / 2;
        for ($i = 1; $i <= $totalPairs; $i++) {
            $cards[] = $i;
            $cards[] = $i;
        }
        shuffle($cards);
    } else {
        $PlayingFieldDimensions = 0;
    }
}
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Memory Game</title>
    <link rel="stylesheet" href="styles.css">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="hideShow.js"></script>
    <style>
        .grid-container {
            display: grid;
            grid-template-columns: repeat(<?php echo $PlayingFieldDimensions; ?>, 120px);
            gap: 15px;
            justify-content: center;
            padding: 20px;
            background: rgba(255, 255, 255, 0.8);
            border-radius: 15px;
            box-shadow: 0 10px 20px rgba(0, 0, 0, 0.2);
            margin-top: 20px;
        }
    </style>
</head>
<body>
    <div id="game-info-container">
        <form action="" method="POST">
            <label for="gridDimensions">Enter grid dimensions:</label>
            <input type="number" name="gridDimensions" min="2" step="2">
            <input type="submit" value="Start">
        </form>
        
        <?php if ($totalPairs > 0): ?>
        <div id="game-data-container">
            <p><strong>Grid Dimensions:</strong> <?php echo htmlspecialchars($PlayingFieldDimensions); ?>x<?php echo htmlspecialchars($PlayingFieldDimensions); ?></p>
            <p><strong>Total Pairs:</strong> <?php echo htmlspecialchars($totalPairs); ?></p>
            <p><strong>Time:</strong> <span id="TimerDisplay">0</span></p>
            <p><strong>Total Guesses:</strong> <span id="guesses">0</span></p>
            <p><strong>Correct Guesses:</strong> <span id="Correct">0</span></p>
            <p><strong>Incorrect Guesses:</strong> <span id="inCorrect">0</span></p>
        </div>

        <div class="grid-container">
            <?php foreach ($cards as $index => $card): ?>
                <div class="playingcards hidden" data-card="<?php echo $card; ?>">?</div>
            <?php endforeach; ?>
        </div>
        <?php else: ?>
            <p>Please enter a valid even grid dimension (e.g., 2, 4, 6).</p>
        <?php endif; ?>
    </div>
</body>
</html>