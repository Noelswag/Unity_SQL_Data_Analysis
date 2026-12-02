<?php
header('Content-Type: application/json');
$servername = "localhost";
$username = "YOUR_DB_USER";
$password = "YOUR_DB_PASSWORD";
$dbname = "YOUR_DB_NAME";

$conn = new mysqli($servername, $username, $password, $dbname);

if ($conn->connect_error) { die(json_encode(["error" => "Conn failed"])); }

// 1. Filter by USER ID (The complex Join)
if (isset($_GET['UID']) && $_GET['UID'] != 0) {
    $uid = intval($_GET['UID']);
    
    // CORRECTED QUERY:
    // We join positions.session_id = sessions.session_id
    // And check where sessions.user_id = the UID we want
    $sql = "SELECT p.x, p.y, p.z 
            FROM positions p 
            JOIN sessions s ON p.session_id = s.session_id 
            WHERE s.user_id = $uid
            ORDER BY p.time ASC";
} 
// 2. Filter by SESSION ID
else if (isset($_GET['SID']) && $_GET['SID'] != 0) {
    $sid = intval($_GET['SID']);
    $sql = "SELECT x, y, z FROM positions WHERE session_id = $sid ORDER BY time ASC";
} 
// 3. Get All
else {
    $sql = "SELECT x, y, z FROM positions ORDER BY time ASC";
}

$result = $conn->query($sql);

$rows = array();
if ($result && $result->num_rows > 0) {
    while($row = $result->fetch_assoc()) {
        // Force numbers to be floats (JSON encodes them better)
        $row['x'] = (float)$row['x'];
        $row['y'] = (float)$row['y'];
        $row['z'] = (float)$row['z'];
        $rows[] = $row;
    }
}

echo json_encode($rows);
$conn->close();
?>