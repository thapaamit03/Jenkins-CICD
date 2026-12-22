pipeline {
    agent any
    triggers { pollSCM('H/2 * * * *') }
    stages {
        stage('Restore') { steps { sh 'dotnet restore' } }
        stage('Build')   { steps { sh 'dotnet build -c Release --no-restore' } }
        stage('Test')    {
            steps { sh 'dotnet test -c Release --no-build --logger junit --results-directory TestResults' }
            post  { always { junit 'TestResults/*.xml' } }
        }
        stage('Publish') { steps { sh 'dotnet publish DemoApi -c Release -o publish' } }
        stage('Deploy')  {
            steps {
                sh 'docker build -t demoapi:${BUILD_NUMBER} -t demoapi:latest .'
                sh 'docker rm -f demoapi || true'
                sh 'docker run -d --name demoapi -p 5080:8080 demoapi:${BUILD_NUMBER}'
                sh 'docker images demoapi --format "{{.Tag}}" | grep -E "^[0-9]+$" | sort -rn | tail -n +6 | xargs -r -I{} docker rmi demoapi:{} || true'
            }
        }
    }
}
