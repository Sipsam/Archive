# 2026_likelion_study third-party materials

## Project findings

Course examples and branch-specific exercises retain their original authorship. A framework license supplies no evidence of permission to redistribute course materials.

[License conditions and audit method](../../archive-licenses.md)

## Evidence coverage

49 distinct blobs across 2 distinct project trees. Each manifest or notice links to one occurrence of its exact bytes. Ref tips sharing a tree are grouped below.

## Preserved snapshots

- c18a15377d983ba547e36099c2a5750ec6564c03 - refs/heads/2026_likelion_study/week4/장성원 (43c3510c5d853c51a7bda579d0aeac129937f5c3)
- cc9e3c5e580474f0b3ff25d438bcebaae178e227 - main (2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2), refs/heads/2026_likelion_study/develop (be98bbffe0cf64236948e916d252486835796bfe)

## Dependency evidence

- [build.gradle](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2026_likelion_study/build.gradle) - 5beb97058093fe5e9103c6e9efcaca46b36403c5

## Declared and resolved packages

License values identify archive declarations or linked version-specific registry metadata. Version ranges identify requested versions. Package distribution notices, modification history and inclusion in shipped artifacts require independent verification.

| Material | Version | Relationship | Declared license | Official package source |
| --- | --- | --- | --- | --- |
| com.mysql:mysql-connector-j | managed / unresolved | runtimeOnly | unverified | [source](https://central.sonatype.com/artifact/com.mysql/mysql-connector-j) |
| org.junit.platform:junit-platform-launcher | managed / unresolved | testRuntimeOnly | unverified | [source](https://central.sonatype.com/artifact/org.junit.platform/junit-platform-launcher) |
| org.projectlombok:lombok | managed / unresolved | annotationProcessor | unverified | [source](https://central.sonatype.com/artifact/org.projectlombok/lombok) |
| org.projectlombok:lombok | managed / unresolved | compileOnly | unverified | [source](https://central.sonatype.com/artifact/org.projectlombok/lombok) |
| org.springdoc:springdoc-openapi-starter-webmvc-ui | 3.0.2 | implementation | unverified | [source](https://central.sonatype.com/artifact/org.springdoc/springdoc-openapi-starter-webmvc-ui/3.0.2) |
| org.springframework.boot:spring-boot-starter-actuator | managed / unresolved | implementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-actuator) |
| org.springframework.boot:spring-boot-starter-actuator-test | managed / unresolved | testImplementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-actuator-test) |
| org.springframework.boot:spring-boot-starter-aspectj | managed / unresolved | implementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-aspectj) |
| org.springframework.boot:spring-boot-starter-data-jpa | managed / unresolved | implementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-data-jpa) |
| org.springframework.boot:spring-boot-starter-data-jpa-test | managed / unresolved | testImplementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-data-jpa-test) |
| org.springframework.boot:spring-boot-starter-validation | managed / unresolved | implementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-validation) |
| org.springframework.boot:spring-boot-starter-validation-test | managed / unresolved | testImplementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-validation-test) |
| org.springframework.boot:spring-boot-starter-webmvc | managed / unresolved | implementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-webmvc) |
| org.springframework.boot:spring-boot-starter-webmvc-test | managed / unresolved | testImplementation | unverified | [source](https://central.sonatype.com/artifact/org.springframework.boot/spring-boot-starter-webmvc-test) |

## Bundled assets and data

Counts refer to distinct objects grouped by filename extension. Authorship, commercial use and redistribution for individual objects remain unverified.

No matching evidence identified in the enumerated paths.

## Existing license and notice evidence

No matching evidence identified in the enumerated paths.

## Rights and release limitations

Project authorship does not establish ownership of all included materials. Where evidence is missing, commercial use, modification, attribution and redistribution terms remain unverified.

## Source-level use

Static import evidence identifies components used by the source. Where a version is unavailable the upstream link identifies the provider only.

- jakarta.persistence - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2026_likelion_study/src/main/java/com/likelion/backend/api/article/entity/Article.java) - [upstream](https://jakarta.ee/specifications/persistence/)
- lombok - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2026_likelion_study/src/main/java/com/likelion/backend/api/article/controller/ArticleController.java) - [upstream](https://projectlombok.org/LICENSE)
- org.springframework - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2026_likelion_study/src/main/java/com/likelion/backend/BackendApplication.java) - [upstream](https://github.com/spring-projects/spring-framework)

## Public release lookup

- [Original releases](https://github.com/Sipsam/2026_likelion_study/releases) - Public metadata unavailable.
- Archive namespace: no matching public tag in the release listing.

## Additional build and environment records

- [gradle/wrapper/gradle-wrapper.properties](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2026_likelion_study/gradle/wrapper/gradle-wrapper.properties)

| Material | Version | Use | Recorded license | Official source |
| --- | --- | --- | --- | --- |
| Gradle | 9.4.1 | wrapper distribution requested; bundled wrapper JAR version independently unverified | Apache-2.0 (Gradle project) | [source](https://github.com/gradle/gradle/blob/v9.4.1/LICENSE) |

The bundled Gradle wrapper JAR contains its original license at `META-INF/LICENSE`. All three copies on main have Git blob `d997cfc60f4cff0e7451d19d49a82fa986695d07`. Preserve the notice with the wrapper. Its configured distribution is identified above.
