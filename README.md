#Config email sender service
dotnet user-secrets set "EmailSettings:Mail" "you_email@example.com"

dotnet user-secrets set "EmailSettings:DisplayName" "Hệ thống Book Store"

dotnet user-secrets set "EmailSettings:Password" "application_gmail_password"

dotnet user-secrets set "EmailSettings:Host" "smtp.gmail.com"

dotnet user-secrets set "EmailSettings:Port" "587"


#Config redis service
dotnet user-secrets set "Redis:InstanceName" "BookStore_"

dotnet user-secrets set "Redis:ConnectionString" "ipaddress_of_redis_server,password=14072003,abortConnect=false"


#Config admin account
dotnet user-secrets set "Admin:Email" "admin_email@example.com"

dotnet user-secrets set "Admin:Password" "something"


#Config image server
dotnet user-secrets set "Api:Image" "link_to_image_server"

dotnet user-secrets set "Api:ImageEndPoint" "link_to_image_endpoint"

