build:
	dotnet build
start:
	dotnet run --project src/WebApi/Host.csproj
nuget:
	nuget pack -NoDefaultExcludes -OutputDirectory nupkg
publish:
	dotnet publish --os linux --arch x64 -c Release --self-contained
publish-to-hub:
	dotnet publish --os linux --arch x64 -c Release -p:ContainerRegistry=docker.io -p:ContainerRepository=genocs/dotnet-webapi --self-contained
tp: # terraform plan
	cd infrastructure/terraform/environments/staging && terraform plan
ta: # terraform apply
	cd infrastructure/terraform/environments/staging && terraform apply
td: # terraform destroy
	cd infrastructure/terraform/environments/staging && terraform destroy
dcu: # docker-compose up : webapi + postgresql
	cd infrastructure/containers && docker-compose -f docker-compose-infrastructure.postgresql.yml up -d
dcd: # docker-compose down : webapi + postgresql
	cd infrastructure/containers && docker-compose -f docker-compose-infrastructure.postgresql.yml down
fds: # force rededeploy aws ecs service
	aws ecs update-service --force-new-deployment --service dotnet-webapi --cluster genocs
gw: # git docker workflow to push docker image to the repository based on the main branch
	@echo triggering github workflow to push docker image to container
	@echo ensure that you have the gh-cli installed and authenticated.
	gh workflow run dotnet-cicd -f push_to_docker=true