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
        stage('Deploy') {
            steps {
                sh '''
                PREV=$(docker inspect --format '{{.Config.Image}}' demoapi 2>/dev/null || true)

                docker build -t demoapi:${BUILD_NUMBER} -t demoapi:latest .
                docker rm -f demoapi || true
                docker run -d --name demoapi -p 5080:8080 demoapi:${BUILD_NUMBER}

                for i in $(seq 1 15); do
                  if curl -fs http://localhost:5080/healthcheck > /dev/null; then
                    echo "Healthy: build ${BUILD_NUMBER} is live"
                    exit 0
                  fi
                  sleep 2
                done

                echo "Health check FAILED"
                docker logs demoapi || true
                docker rm -f demoapi
                if [ -n "$PREV" ]; then
                  docker run -d --name demoapi -p 5080:8080 "$PREV"
                  echo "Rolled back to $PREV"
                fi
                exit 1
                '''
            }
        }
    }
}
