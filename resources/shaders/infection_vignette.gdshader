shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 0.0;
uniform float darkness : hint_range(0.0, 1.0) = 0.6;

void fragment() {
	float d = length(UV - vec2(0.5)) * 1.414;
	float dark = smoothstep(0.4, 1.0, d) * intensity * darkness;
	COLOR = vec4(0.0, 0.0, 0.02, dark);
}