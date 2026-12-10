# Build the runnable Quarkus application before starting a container.
# Do not put passwords or realm secrets in this image.
FROM quay.io/keycloak/keycloak:26.8.2
ENV KC_DB=postgres
ENV KC_CACHE=local
ENV JAVA_OPTS_KC_HEAP="-Xms128m -Xmx768m"
ENV JAVA_OPTS_APPEND="-XX:ActiveProcessorCount=2"
RUN /opt/keycloak/bin/kc.sh build && /opt/keycloak/bin/kc.sh show-config >/dev/null
