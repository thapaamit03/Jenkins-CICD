pipeline {
    agent any
    stages {
        stage('Restore') { steps { sh 'dotnet restore' } }
        stage('Build')   { steps { sh 'dotnet build -c Release --no-restore' } }
        stage('Test')    { steps { sh 'dotnet test -c Release --no-build' } }
        stage('Publish') { steps { sh 'dotnet publish DemoApi -c Release -o publish' } }
    }
}
