let timerInterval;
let timeElapsed = 0;

let firstCard = null;
let secondCard = null;

let clickCounter = 0;

function initializeGame() {
    addCardClickEventListeners();
    startTimer();
}

function saveScoreToDatabase(playerName, numberTries, duration) {
    const xhr = new XMLHttpRequest();
    xhr.open('POST', 'save_score.php', true);
    xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4 && xhr.status === 200) {
            console.log("Server response:", xhr.responseText);
        }
    };
    xhr.send(`playerName=${encodeURIComponent(playerName)}&numberTries=${numberTries}&duration=${duration}`);
}

function startTimer() {
    timerInterval = setInterval(function() {
        timeElapsed++;
        displayTime(timeElapsed);
    }, 1000);
}

function displayTime(seconds) {
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const secondsRemaining = seconds % 60;
    
    document.getElementById('timer').textContent = `${pad(hours)}:${pad(minutes)}:${pad(secondsRemaining)}`;
}

function pad(num) {
    return num < 10 ? `0${num}` : num;
}

function stopTimer() {
    clearInterval(timerInterval);
}

function incrementClickCounter() {
    clickCounter++;
    document.getElementById('clickCounter').textContent = `Clicks: ${clickCounter}`;
}

function addCardClickEventListeners() {
    const cards = document.querySelectorAll('.cards');
    cards.forEach(card => {
        card.addEventListener('click', function() {
            handleCardClick(card);
        });
    });
    document.getElementById('resetButton').addEventListener('click', function() {
        resetGame();
    });
    document.getElementById('playAgainButton').addEventListener('click', function() {
        resetGame(); // Reset game when play again is clicked
        document.getElementById('endGameNotification').classList.add('hidden');
    });
    document.getElementById('submitScoreButton').addEventListener('click', function() {
        const playerName = document.getElementById('playerName').value;
        if (playerName) {
            saveScoreToDatabase(playerName, clickCounter, timeElapsed);
        }
    });
}

function handleCardClick(card) {
    if (card.classList.contains('matched')) {
        return;
    }
    if (firstCard === null) {
        firstCard = card;
        revealCard(firstCard);
    } 
    else if (secondCard === null && card !== firstCard) {
        secondCard = card;
        revealCard(secondCard);

        incrementClickCounter();

        if (firstCard.getAttribute("data-value") === secondCard.getAttribute("data-value")) {
            handleMatch();
        } else {
            handleMismatch();
        }
    }
}

function revealCard(card) {
    card.style.backgroundColor = "lightblue"; 
    cardValueReveal = card.getAttribute("data-value");

    card.textContent = cardValueReveal;
}

function handleMatch() {
    setTimeout(() => {
        firstCard.style.backgroundColor = "green";
        secondCard.style.backgroundColor = "green";

        firstCard.classList.add('matched');
        secondCard.classList.add('matched');
        
        if (document.querySelectorAll('.matched').length === 20) {
            endGame();
        }
        console.log(firstCard, secondCard);
        resetSelection();
    }, 500);
}

function handleMismatch() {
    setTimeout(() => {
        resetCard(firstCard);
        resetCard(secondCard);
        console.log(firstCard, secondCard);
        resetSelection();
    }, 1000);
}

function resetCard(card) {
    card.style.backgroundColor = "";
    card.textContent = "hello";
}

function resetSelection() {
    firstCard = null;
    secondCard = null;
}

function resetGame() {
    clearInterval(timerInterval); // Stop the timer
    timeElapsed = 0;
    clickCounter = 0;
    document.getElementById('timer').textContent = '00:00:00';
    document.getElementById('clickCounter').textContent = 'Clicks: 0';

    // Reset all cards (hide them, reset their state)
    const cards = document.querySelectorAll('.cards');
    cards.forEach(card => {
        card.classList.remove('matched');
        card.style.backgroundColor = "";
        card.textContent = "hello";
    });

    // Reinitialize the game
    startTimer();
    resetSelection();
}

function endGame() {
    stopTimer(); // Stop the timer
    document.getElementById('finalTime').textContent = document.getElementById('timer').textContent;
    document.getElementById('finalClicks').textContent = clickCounter;
    document.getElementById('endGameNotification').classList.remove('hidden');
}

