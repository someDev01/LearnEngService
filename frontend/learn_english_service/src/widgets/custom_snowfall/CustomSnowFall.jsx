
import { useEffect, useRef } from 'react';

function drawSnowflake(ctx, x, y, radius, rotation, opacity) {
  ctx.save();
  ctx.translate(x, y);
  ctx.rotate(rotation);

  ctx.strokeStyle = `rgba(255, 255, 255, ${opacity})`;
  ctx.lineWidth = Math.max(1, radius * 0.14);
  ctx.lineCap = 'round';

  for (let i = 0; i < 6; i++) {
    ctx.rotate(Math.PI / 3);


    ctx.beginPath();
    ctx.moveTo(0, 0);
    ctx.lineTo(0, -radius);
    ctx.stroke();

    const branchStart = -radius * 0.55;
    const branchLength = radius * 0.35;

    ctx.beginPath();
    ctx.moveTo(0, branchStart);
    ctx.lineTo(-branchLength * 0.7, branchStart - branchLength * 0.7);
    ctx.moveTo(0, branchStart);
    ctx.lineTo(branchLength * 0.7, branchStart - branchLength * 0.7);
    ctx.stroke();
  }

  ctx.restore();
}

function CustomSnowFall({ snowflakeCount, style = {} }) {
  const canvasRef = useRef(null);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');

    let animationFrameId;
    let width = (canvas.width = window.innerWidth);
    let height = (canvas.height = window.innerHeight);

    const handleResize = () => {
      if (!canvas) return;
      width = canvas.width = window.innerWidth;
      height = canvas.height = window.innerHeight;
    };

    window.addEventListener('resize', handleResize);

    const flakes = Array.from({ length: snowflakeCount }, () => ({
      x: Math.random() * width,
      y: Math.random() * height,
      r: Math.random() * 5 + 4, 
      speedY: Math.random() * 0.9 + 0.4,
      speedX: Math.random() * 0.6 - 0.3,
      opacity: Math.random() * 0.45 + 0.45,
      rotation: Math.random() * Math.PI * 2,
      rotationSpeed: (Math.random() - 0.5) * 0.02,
    }));

    const render = () => {
      ctx.clearRect(0, 0, width, height);

      for (const flake of flakes) {
        drawSnowflake(ctx, flake.x, flake.y, flake.r, flake.rotation, flake.opacity);

        flake.y += flake.speedY;
        flake.x += flake.speedX;
        flake.rotation += flake.rotationSpeed;

        if (flake.y > height + flake.r) {
          flake.y = -flake.r;
          flake.x = Math.random() * width;
        }
        if (flake.x > width + flake.r) flake.x = -flake.r;
        if (flake.x < -flake.r) flake.x = width + flake.r;
      }

      animationFrameId = requestAnimationFrame(render);
    };

    render();

    return () => {
      window.removeEventListener('resize', handleResize);
      cancelAnimationFrame(animationFrameId);
    };
  }, [snowflakeCount]);

  return (
    <canvas
      ref={canvasRef}
      style={{
        position: 'fixed',
        top: 0,
        left: 0,
        width: '100vw',
        height: '100vh',
        zIndex: 9999,
        pointerEvents: 'none',
        ...style,
      }}
    />
  );
}

export default CustomSnowFall;