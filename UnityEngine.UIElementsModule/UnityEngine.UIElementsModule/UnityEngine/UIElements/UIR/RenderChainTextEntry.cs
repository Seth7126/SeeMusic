using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000312 RID: 786
	public sealed class RenderChainTextEntry : ValueType
	{
		// Token: 0x060029BB RID: 10683 RVA: 0x000C3D94 File Offset: 0x000C1F94
		// Note: this type is marked as 'beforefieldinit'.
		static RenderChainTextEntry()
		{
			Il2CppClassPointerStore<RenderChainTextEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "RenderChainTextEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChainTextEntry>.NativeClassPtr);
			RenderChainTextEntry.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainTextEntry>.NativeClassPtr, "command");
			RenderChainTextEntry.NativeFieldInfoPtr_firstVertex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainTextEntry>.NativeClassPtr, "firstVertex");
			RenderChainTextEntry.NativeFieldInfoPtr_vertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainTextEntry>.NativeClassPtr, "vertexCount");
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x0000679C File Offset: 0x0000499C
		public RenderChainTextEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x000C3E00 File Offset: 0x000C2000
		public RenderChainTextEntry()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChainTextEntry>.NativeClassPtr))
		{
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x060029BE RID: 10686 RVA: 0x000C3E14 File Offset: 0x000C2014
		// (set) Token: 0x060029BF RID: 10687 RVA: 0x000C3E48 File Offset: 0x000C2048
		public unsafe RenderChainCommand command
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainTextEntry.NativeFieldInfoPtr_command);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainTextEntry.NativeFieldInfoPtr_command), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x060029C0 RID: 10688 RVA: 0x000C3E70 File Offset: 0x000C2070
		// (set) Token: 0x060029C1 RID: 10689 RVA: 0x000C3E98 File Offset: 0x000C2098
		public unsafe int firstVertex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainTextEntry.NativeFieldInfoPtr_firstVertex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainTextEntry.NativeFieldInfoPtr_firstVertex)) = value;
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x060029C2 RID: 10690 RVA: 0x000C3EBC File Offset: 0x000C20BC
		// (set) Token: 0x060029C3 RID: 10691 RVA: 0x000C3EE4 File Offset: 0x000C20E4
		public unsafe int vertexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainTextEntry.NativeFieldInfoPtr_vertexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainTextEntry.NativeFieldInfoPtr_vertexCount)) = value;
			}
		}

		// Token: 0x04001D2E RID: 7470
		private static readonly IntPtr NativeFieldInfoPtr_command;

		// Token: 0x04001D2F RID: 7471
		private static readonly IntPtr NativeFieldInfoPtr_firstVertex;

		// Token: 0x04001D30 RID: 7472
		private static readonly IntPtr NativeFieldInfoPtr_vertexCount;
	}
}
