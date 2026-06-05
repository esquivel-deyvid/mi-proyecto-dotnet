pipeline {
    agent any

    stages {
        stage('Clonar repositorio') {
            steps {
                echo 'Repositorio clonado correctamente'
            }
        }

        stage('Restaurar dependencias') {
            steps {
                bat 'dotnet restore mi-proyecto.csproj'
                bat 'dotnet restore tests/tests.csproj'
            }
        }

        stage('Compilar proyecto') {
            steps {
                bat 'dotnet build mi-proyecto.csproj --configuration Release'
            }
        }

        stage('Ejecutar pruebas') {
            steps {
                bat 'dotnet test tests/tests.csproj --configuration Release'
            }
        }

        stage('Publicar aplicacion') {
            steps {
                bat 'dotnet publish mi-proyecto.csproj -c Release -o output'
            }
        }
    }
}