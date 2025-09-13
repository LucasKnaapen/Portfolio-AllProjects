var firstCard = null;
var secondCard = null;
    
    function makeDivs(){
        const names = ["aaron", "sven", "stan", "danny", "wout"];
        const container = document.getElementById("container");
        
        // First 5 divs with just text and data-value
        names.forEach(name => {
        const div = document.createElement("div");
        div.setAttribute("data-value", name);
        div.textContent = `Div with data-value: ${name}`;
        div.className = ("text-div");
        container.appendChild(div);
        });
        
        // Next 5 divs with images
        names.forEach(name => {
        const div = document.createElement("div");
        div.className = "image-div";
        div.setAttribute("data-value", name);
        
        
        const img = document.createElement("img");
        img.src = `images/${name}.jpg`;
        img.alt = `${name}'s picture`;
        
        div.appendChild(img);
        container.appendChild(div);
        });
        addCardClickEventListeners();
    }


    function addCardClickEventListeners() {
        const cards = document.querySelectorAll('.text-div');
        cards.forEach(card => {
            card.addEventListener('click', function() {
                handleCardClick(card);
                Test(this.getAttribute('data-value'));
            });
        });

        // Voeg click event toe aan alle image-divs
        document.querySelectorAll('.image-div').forEach(div => {
            div.addEventListener('click', function () {
                Test(this.getAttribute('data-value'));
                handleCardClick(div);
            });
        });
    }

    function handleCardClick(card) {
        if (card.classList.contains('matched')) {
            return;
        }
        if (firstCard === null) {
            firstCard = card;
        } 
        else if (secondCard === null && card !== firstCard) {
            secondCard = card;

            if (firstCard.getAttribute("data-value") === secondCard.getAttribute("data-value")) {
                handleMatch();
            } else {
                handleMismatch();
            }
        }
    }

    function handleMatch() {
        setTimeout(() => {
            firstCard.style.backgroundColor = "green";
            secondCard.style.backgroundColor = "green";
    
            firstCard.classList.add('matched');
            secondCard.classList.add('matched');
            Test();
            if (document.querySelectorAll('.matched').length === 10) {
                
            }
            console.log(firstCard, secondCard);
        }, 500);
    }
    
    function handleMismatch() {
        setTimeout(() => {
            console.log(firstCard, secondCard);
        }, 1000);
    }
    function Test(){
        console.log("sss");
    }