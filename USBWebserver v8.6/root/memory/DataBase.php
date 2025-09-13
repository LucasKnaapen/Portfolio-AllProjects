<?php

function dbConnect()
    {
        $servername = "localhost";
        $username = "root";
        $password = "usbw";
        $dbname = "memory";

        $conn = new mysqli($servername, $username, $password, $dbname);
        
        if($conn->connect_error)
        {
            die("Connection failed: " . $conn->connect_error);
        }

        return $conn;
    }

function GetScores()
    {
        $conn = dbConnect();
    
        $sql = "SELECT * FROM scores";
    
        $resource = $conn->query($sql) or die($conn->error);
    
        $Scores = $resource->fetch_all(MYSQLI_ASSOC);
    
        return $Scores;
    }