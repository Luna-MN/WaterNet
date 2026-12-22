shader_type canvas_item;

uniform vec4 dark_color : source_color = vec4(0.53, 0.60, 0.45, 1.0);

uniform float top_y = 0.0;
uniform float bottom_y = 100.0;

uniform float strength : hint_range(0.0, 1.0) = 1;
uniform float coverage : hint_range(0.01, 1.0) = 0.8;

varying float local_y;

void vertex()
{
	local_y = VERTEX.y;
}

void fragment()
{
	float height = max(bottom_y - top_y, 0.001);

	float gradient = clamp(
		(local_y - top_y) / height,
		0.0,
		1.0
	);

	float shading = 1.0 - smoothstep(
		0.0,
		coverage,
		gradient
	);

	COLOR.rgb = mix(
		COLOR.rgb,
		dark_color.rgb,
		shading * strength
	);
}
