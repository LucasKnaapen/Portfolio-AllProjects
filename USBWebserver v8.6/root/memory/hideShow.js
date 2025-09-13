$(document).ready(function(){
    let flippedCards = [];
    let guessedCorrect = 0; 
    let guessedIncorrect = 0; 
    let totalGuesses = 0;
    let totalPairs = $(".playingcards").length / 2; 

    var timerActive = false;
    var timer; 

    $(".playingcards").click(function(){
        if (!timerActive){
            startTimer();
            timerActive = true;
        }
        if ($(this).hasClass("matched") || flippedCards.length >= 2 || flippedCards.includes($(this))) return;

        $(this).removeClass("hidden").text($(this).data("card"));
        flippedCards.push($(this));

        if (flippedCards.length === 2) {
            let card1 = flippedCards[0];
            let card2 = flippedCards[1];

            if (card1.is(card2)) { 
                sameCard(card1);
            } else if (card1.data("card") === card2.data("card")) {
                match(card1, card2);
            } else {
                incorrect(card1, card2);
            }
        }
    });

    function sameCard(card) {
        setTimeout(() => {
            card.addClass("hidden").text("?");
            flippedCards = [];
            totalGuesses++;
            guessedIncorrect++;
            updateScore();
        }, 500);
    }

    function match(card1, card2) {
        setTimeout(() => {
            card1.addClass("matched");
            card2.addClass("matched");
            flippedCards = [];
            guessedCorrect++;
            totalGuesses++;
            updateScore();
            if (guessedCorrect === totalPairs) {
                stopTimer();
                scoreScreen();
            }
        },);
    }

    function incorrect(card1, card2) {
        setTimeout(() => {
            card1.addClass("hidden").text("?");
            card2.addClass("hidden").text("?");
            
            flippedCards = [];
            guessedIncorrect++;
            totalGuesses++;

            updateScore();
        }, 1000);
    }

    function updateScore() {
        $("#guesses").text(totalGuesses);
        $("#Correct").text(guessedCorrect);
        $("#inCorrect").text(guessedIncorrect);
    }

    function startTimer(){
        var sec = 0;
        timer = setInterval(function(){
            $("#TimerDisplay").text(sec);
            sec++;
        }, 1000);
    }

    function stopTimer() {
        clearInterval(timer);
        timerActive = false;
    }

    function scoreScreen() {
        const modal = $('<div id="scoreModal" class="modal"></div>');
        const modalContent = $('<div class="modal-content"></div>');
        
        modalContent.append("<h2>Finish!</h2>");
        modalContent.append(`<p><strong>Total pairs:</strong> ${totalPairs}</p>`);
        modalContent.append(`<p><strong>Correct Guesses:</strong> ${guessedCorrect}</p>`);
        modalContent.append(`<p><strong>Incorrect Guesses:</strong> ${guessedIncorrect}</p>`);
        modalContent.append(`<p><strong>Total Guesses:</strong> ${totalGuesses}</p>`);
        modalContent.append(`<p><strong>Time Taken:</strong> ${$("#TimerDisplay").text()} seconds</p>`);
        
        const closeButton = $('<button id="closeModal">Play Again</button>');
        closeButton.click(function() {
            modal.remove();
            location.reload();
        });
        
        modalContent.append(closeButton);
        modal.append(modalContent);
        $('body').append(modal);
    
        $('.modal').css({
            display: 'flex',
            position: 'fixed',
            zIndex: 1000,
            left: 0,
            top: 0,
            width: '100%',
            height: '100%',
            backgroundColor: 'rgba(255, 82, 119, 0.1)',
            backdropFilter: 'blur(5px)', 
            justifyContent: 'center',
            alignItems: 'center'
        });
    
        $('.modal-content').css({
            backgroundColor: '#fff',
            padding: '20px',
            borderRadius: '15px',
            textAlign: 'center',
            width: '30%'
        });
    
        $('#closeModal').css({
            marginTop: '20px',
            padding: '12px',
            fontSize: '18px',
            cursor: 'pointer',
            background: '#ff5277',
            color: 'white',
            border: 'none',
            borderRadius: '8px'
        });
    }
});