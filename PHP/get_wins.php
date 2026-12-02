<?php
header('Content-Type: application/json');
error_reporting(0);
$conn = new mysqli("localhost", "YOUR_DB_USER", "YOUR_DB_PASSWORD", "YOUR_DB_NAME");

$mode = $_GET['mode'];
$id = intval($_GET['id']);

// HARDCODED COORDINATES: Change these to your actual Win Zone location!
$winX = 60.0;
$winY = 0.0;
$winZ = -15.0;

if ($mode == "SID") {
    $sql = "SELECT $winX AS x, $winY AS y, $winZ AS z, 'Victory' AS sub_type 
            FROM victory_table WHERE session_id = $id";
} else {
    // Base query
    $sql = "SELECT $winX AS x, $winY AS y, $winZ AS z, 'Victory' AS sub_type 
            FROM victory_table v 
            JOIN sessions s ON v.session_id = s.session_id";

    // Only filter by user ID if ID is NOT 0
    if ($id != 0) {
        $sql .= " WHERE s.user_id = $id";
    }
}

$result = $conn->query($sql);
$rows = [];
if ($result) {
    while($row = $result->fetch_assoc()) {
        $row['x'] = (float)$row['x'];
        $row['y'] = (float)$row['y'];
        $row['z'] = (float)$row['z'];
        $rows[] = $row;
    }
}
echo json_encode(["items" => $rows]);
?>