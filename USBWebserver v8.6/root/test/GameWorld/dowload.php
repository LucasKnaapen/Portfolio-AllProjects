<?php
$file = "C:\Users\lucas\OneDrive\roc\c#\arduino_appr_lucasknaapen.zip";
        header('Content-Type: application/octet-stream');
        header('Content-Disposition: attachment; filename="'.basename($file).'"');
        readfile($file);
            exit;
    ?>