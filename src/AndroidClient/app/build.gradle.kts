
plugins {
    alias(libs.plugins.android.application)
}

android {
    namespace = "com.bolsillofeliz.android"

    compileSdk {
        version = release(37)
    }

    defaultConfig {
        applicationId = "com.bolsillofeliz.android"
        minSdk = 26
        targetSdk = 37
        versionCode = 1
        versionName = "1.0"

        testInstrumentationRunner = "androidx.test.runner.AndroidJUnitRunner"
    }

    buildTypes {
        release {
            optimization {
                enable = false
            }
        }
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_11
        targetCompatibility = JavaVersion.VERSION_11
    }

    buildFeatures {
        viewBinding = true
        buildConfig = true
    }
}

dependencies {

    // Dependencias originales
    implementation(libs.androidx.activity.ktx)
    implementation(libs.androidx.appcompat)
    implementation(libs.androidx.constraintlayout)
    implementation(libs.androidx.core.ktx)
    implementation(libs.material)

    // Retrofit - Conexion con la API
    implementation("com.squareup.retrofit2:retrofit:2.11.0")

    // Gson - Conversion de JSON
    implementation("com.squareup.retrofit2:converter-gson:2.11.0")

    // OkHttp - Autenticacion JWT
    implementation("com.squareup.okhttp3:okhttp:4.12.0")

    // Coroutines - Operaciones asincronas
    implementation("org.jetbrains.kotlinx:kotlinx-coroutines-android:1.9.0")

    // Lifecycle
    implementation("androidx.lifecycle:lifecycle-runtime-ktx:2.8.7")
    implementation("androidx.lifecycle:lifecycle-viewmodel-ktx:2.8.7")

    // RecyclerView - Listado de registros
    implementation("androidx.recyclerview:recyclerview:1.3.2")

    implementation("androidx.drawerlayout:drawerlayout:1.2.0")

    // Pruebas
    testImplementation(libs.junit)
    androidTestImplementation(libs.androidx.espresso.core)
    androidTestImplementation(libs.androidx.junit)
}
