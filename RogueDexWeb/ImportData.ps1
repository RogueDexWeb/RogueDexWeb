$client = new-object System.Net.WebClient
$sheetid = "1uluMZO9ExTbWlCJzRkih6mjxMSqgeZXRIz_oZnR7M3s"

$gid = "970183242"
$sheetname = "data.SPECIES"
$range = "A1:BA"
$client.DownloadFile("https://docs.google.com/spreadsheets/d/$sheetid/export?format=csv&gid=$gid&range=$range", "wwwroot/data/$sheetname.csv")
import-csv "wwwroot/data/$sheetname.csv" | ConvertTo-Json | Set-Content -Path "wwwroot/data/$sheetname.json" -Encoding utf8