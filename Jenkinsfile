pipeline {
    agent any
    triggers { pollSCM('H/2 * * * *') }
    stages {
        stage('Restore') { steps { sh 'dotnet restore' } }

        stage('Security: packages') {
            steps {
                sh '''
                dotnet list package --vulnerable --include-transitive 2>&1 | tee vuln.txt
                if grep -q "has the following vulnerable packages" vuln.txt; then
                  echo "FAILED: vulnerable packages found"
                  exit 1
                fi
                '''
            }
        }

        stage('Build') {
            steps { sh 'dotnet build -c Release --no-restore --no-incremental -warnaserror' }
        }

        stage('Test') {
            steps { sh 'dotnet test -c Release --no-build --logger junit --results-directory TestResults' }
            post  { always { junit 'TestResults/*.xml' } }
        }

        stage('Deploy') {
            when { expression { env.BRANCH_NAME == null || env.BRANCH_NAME == 'main' } }
            steps {
                sh '''
                PREV=$(docker inspect --format '{{.Config.Image}}' demoapp-api-1 2>/dev/null || true)

                mkdir -p certs
                cp /usr/local/share/ca-certificates/cloudflare-*.crt certs/

                docker rm -f demoapi || true
                TAG=${BUILD_NUMBER} docker compose -p demoapp up -d --build
                docker tag demoapi:${BUILD_NUMBER} demoapi:latest

                for i in $(seq 1 15); do
                  if curl -fs http://localhost:5080/healthcheck > /dev/null; then
                    echo "Healthy: build ${BUILD_NUMBER} is live"
                    exit 0
                  fi
                  sleep 2
                done

                echo "Health check FAILED"
                docker compose -p demoapp logs api || true
                if [ -n "$PREV" ]; then
                  TAG=${PREV#demoapi:} docker compose -p demoapp up -d --no-build
                  echo "Rolled back to $PREV"
                fi
                exit 1
                '''
            }
        }
    }
 post {
	failure {
            mail to: 'amithapamagar8@gmail.com',
		subject: "Failed: ${env.JOB_NAME} #${env.BUILD_NUMBER}",
	        body: "Build failed. Details: ${env.BUILD_URL}console"
	    }
	 fixed {
	     mail to: 'amitthapamagar8@gmail.com',
	         subject: "Back to normal: ${env.JOB_NAME} #${env.BUILD_NUMBER}",
		 body: "The build is passing again: ${env.BUILD_URL}"
	    }
     }
}
