using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000259 RID: 601
	public class MeshGenerationContext : Object
	{
		// Token: 0x06001F1D RID: 7965 RVA: 0x00091EE4 File Offset: 0x000900E4
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshGenerationContext(IStylePainter painter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGenerationContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(painter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContext.NativeMethodInfoPtr__ctor_Internal_Void_IStylePainter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x00091F48 File Offset: 0x00090148
		// Note: this type is marked as 'beforefieldinit'.
		static MeshGenerationContext()
		{
			Il2CppClassPointerStore<MeshGenerationContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MeshGenerationContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGenerationContext>.NativeClassPtr);
			MeshGenerationContext.NativeFieldInfoPtr_painter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContext>.NativeClassPtr, "painter");
			MeshGenerationContext.NativeMethodInfoPtr__ctor_Internal_Void_IStylePainter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContext>.NativeClassPtr, 100666866);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x000022B4 File Offset: 0x000004B4
		public MeshGenerationContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001F20 RID: 7968 RVA: 0x00091FA0 File Offset: 0x000901A0
		// (set) Token: 0x06001F21 RID: 7969 RVA: 0x00091FD4 File Offset: 0x000901D4
		public unsafe IStylePainter painter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContext.NativeFieldInfoPtr_painter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStylePainter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContext.NativeFieldInfoPtr_painter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x00091FFC File Offset: 0x000901FC
		public VisualElement visualElement
		{
			get
			{
				return this.painter.visualElement;
			}
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x0009201C File Offset: 0x0009021C
		public MeshWriteData Allocate(int vertexCount, int indexCount, [Optional] Texture texture)
		{
			return this.painter.DrawMesh(vertexCount, indexCount, texture, null, MeshGenerationContext.MeshFlags.None);
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x00092040 File Offset: 0x00090240
		public MeshWriteData Allocate(int vertexCount, int indexCount, Texture texture, Material material, MeshGenerationContext.MeshFlags flags)
		{
			return this.painter.DrawMesh(vertexCount, indexCount, texture, material, flags);
		}

		// Token: 0x04001551 RID: 5457
		private static readonly IntPtr NativeFieldInfoPtr_painter;

		// Token: 0x04001552 RID: 5458
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IStylePainter_0;

		// Token: 0x0200025A RID: 602
		[Flags]
		public enum MeshFlags
		{
			// Token: 0x04001554 RID: 5460
			None = 0,
			// Token: 0x04001555 RID: 5461
			UVisDisplacement = 1,
			// Token: 0x04001556 RID: 5462
			SkipDynamicAtlas = 2
		}
	}
}
