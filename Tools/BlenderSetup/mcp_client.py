"""Use the installed MCP server over stdio to verify and operate the workshop."""
import asyncio, base64, json, os, sys
from pathlib import Path
from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client

root=Path(__file__).resolve().parents[2]
async def main():
    env=dict(os.environ,DISABLE_TELEMETRY='true',PYTHONIOENCODING='utf-8',BLENDER_HOST='127.0.0.1',BLENDER_PORT='9876')
    server=StdioServerParameters(command=str(Path.home()/'.local/bin/mcp-for-blender.exe'),env=env)
    async with stdio_client(server) as (read,write):
        async with ClientSession(read,write) as session:
            await session.initialize()
            if len(sys.argv)==1:
                result=(await session.list_tools()).model_dump(mode='json')
            else:
                request=json.loads(Path(sys.argv[1]).read_text(encoding='utf8'))
                result=(await session.call_tool(request['name'],request.get('arguments',{}))).model_dump(mode='json')
            for index, block in enumerate(result.get('content', [])):
                if block.get('type') == 'image':
                    suffix = '.png' if block.get('mimeType') == 'image/png' else '.jpg'
                    image_path = root / f'QA/Characters/mcp-viewport-{index}{suffix}'
                    image_path.write_bytes(base64.b64decode(block.pop('data')))
                    block['saved_path'] = str(image_path)
            out=root/'QA/Characters/mcp-last-result.json'
            out.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf8')
            print(json.dumps(result,ensure_ascii=False))
asyncio.run(main())
