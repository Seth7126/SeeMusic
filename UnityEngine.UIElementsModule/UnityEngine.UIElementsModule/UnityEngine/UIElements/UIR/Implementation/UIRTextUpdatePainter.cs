using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR.Implementation
{
	// Token: 0x02000350 RID: 848
	public class UIRTextUpdatePainter : Object
	{
		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x000D6594 File Offset: 0x000D4794
		public unsafe MeshGenerationContext meshGenerationContext
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_get_meshGenerationContext_Public_get_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshGenerationContext>(intPtr3) : null;
			}
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000D65EC File Offset: 0x000D47EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672819, RefRangeEnd = 672820, XrefRangeStart = 672812, XrefRangeEnd = 672819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRTextUpdatePainter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000D6638 File Offset: 0x000D4838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672849, RefRangeEnd = 672850, XrefRangeStart = 672820, XrefRangeEnd = 672849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Begin(VisualElement ve, UIRenderDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_Begin_Public_Void_VisualElement_UIRenderDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000D66AC File Offset: 0x000D48AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 672850, XrefRangeEnd = 672857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void End()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_End_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000D66F0 File Offset: 0x000D48F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672865, RefRangeEnd = 672866, XrefRangeStart = 672857, XrefRangeEnd = 672865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000D6734 File Offset: 0x000D4934
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawRectangle(MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_DrawRectangle_Public_Virtual_Final_New_Void_RectangleParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000D6794 File Offset: 0x000D4994
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawImmediate(Action callback, bool cullingEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_DrawImmediate_Public_Virtual_Final_New_Void_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000D6800 File Offset: 0x000D4A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 672866, XrefRangeEnd = 672891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawText(MeshGenerationContextUtils.TextParams textParams, ITextHandle handle, float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRTextUpdatePainter.NativeMethodInfoPtr_DrawText_Public_Virtual_Final_New_Void_TextParams_ITextHandle_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000D688C File Offset: 0x000D4A8C
		// Note: this type is marked as 'beforefieldinit'.
		static UIRTextUpdatePainter()
		{
			Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR.Implementation", "UIRTextUpdatePainter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr);
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_CurrentElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_CurrentElement");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_TextEntryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_TextEntryIndex");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_DudVerts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_DudVerts");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_DudIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_DudIndices");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_MeshDataVerts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_MeshDataVerts");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_XFormClipPages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_XFormClipPages");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_IDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_IDs");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_Flags");
			UIRTextUpdatePainter.NativeFieldInfoPtr_m_OpacityColorPages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "m_OpacityColorPages");
			UIRTextUpdatePainter.NativeFieldInfoPtr_field_Private_MeshGenerationContext_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, "<meshGenerationContext>k__BackingField");
			UIRTextUpdatePainter.NativeMethodInfoPtr_get_meshGenerationContext_Public_get_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668411);
			UIRTextUpdatePainter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668412);
			UIRTextUpdatePainter.NativeMethodInfoPtr_Begin_Public_Void_VisualElement_UIRenderDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668413);
			UIRTextUpdatePainter.NativeMethodInfoPtr_End_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668414);
			UIRTextUpdatePainter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668415);
			UIRTextUpdatePainter.NativeMethodInfoPtr_DrawRectangle_Public_Virtual_Final_New_Void_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668416);
			UIRTextUpdatePainter.NativeMethodInfoPtr_DrawImmediate_Public_Virtual_Final_New_Void_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668417);
			UIRTextUpdatePainter.NativeMethodInfoPtr_DrawText_Public_Virtual_Final_New_Void_TextParams_ITextHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRTextUpdatePainter>.NativeClassPtr, 100668418);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIRTextUpdatePainter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06002DDF RID: 11743 RVA: 0x000D6A24 File Offset: 0x000D4C24
		// (set) Token: 0x06002DE0 RID: 11744 RVA: 0x000D6A58 File Offset: 0x000D4C58
		public unsafe VisualElement m_CurrentElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_CurrentElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_CurrentElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06002DE1 RID: 11745 RVA: 0x000D6A80 File Offset: 0x000D4C80
		// (set) Token: 0x06002DE2 RID: 11746 RVA: 0x000D6AA8 File Offset: 0x000D4CA8
		public unsafe int m_TextEntryIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_TextEntryIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_TextEntryIndex)) = value;
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x000D6ACC File Offset: 0x000D4CCC
		// (set) Token: 0x06002DE4 RID: 11748 RVA: 0x000D6AFE File Offset: 0x000D4CFE
		public NativeArray<Vertex> m_DudVerts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_DudVerts);
				return new NativeArray<Vertex>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<Vertex>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_DudVerts), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<Vertex>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x000D6B34 File Offset: 0x000D4D34
		// (set) Token: 0x06002DE6 RID: 11750 RVA: 0x000D6B66 File Offset: 0x000D4D66
		public NativeArray<ushort> m_DudIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_DudIndices);
				return new NativeArray<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_DudIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x000D6B9C File Offset: 0x000D4D9C
		// (set) Token: 0x06002DE8 RID: 11752 RVA: 0x000D6BCE File Offset: 0x000D4DCE
		public NativeSlice<Vertex> m_MeshDataVerts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_MeshDataVerts);
				return new NativeSlice<Vertex>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeSlice<Vertex>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_MeshDataVerts), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeSlice<Vertex>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x000D6C04 File Offset: 0x000D4E04
		// (set) Token: 0x06002DEA RID: 11754 RVA: 0x000D6C2C File Offset: 0x000D4E2C
		public unsafe Color32 m_XFormClipPages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_XFormClipPages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_XFormClipPages)) = value;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x000D6C50 File Offset: 0x000D4E50
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x000D6C78 File Offset: 0x000D4E78
		public unsafe Color32 m_IDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_IDs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_IDs)) = value;
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x000D6C9C File Offset: 0x000D4E9C
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x000D6CC4 File Offset: 0x000D4EC4
		public unsafe Color32 m_Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_Flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_Flags)) = value;
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x000D6CE8 File Offset: 0x000D4EE8
		// (set) Token: 0x06002DF0 RID: 11760 RVA: 0x000D6D10 File Offset: 0x000D4F10
		public unsafe Color32 m_OpacityColorPages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_OpacityColorPages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_m_OpacityColorPages)) = value;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x000D6D34 File Offset: 0x000D4F34
		// (set) Token: 0x06002DF2 RID: 11762 RVA: 0x000D6D68 File Offset: 0x000D4F68
		public unsafe MeshGenerationContext field_Private_MeshGenerationContext_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_field_Private_MeshGenerationContext_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshGenerationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRTextUpdatePainter.NativeFieldInfoPtr_field_Private_MeshGenerationContext_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x00013F77 File Offset: 0x00012177
		public void DrawBorder(MeshGenerationContextUtils.BorderParams borderParams)
		{
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x000D6D90 File Offset: 0x000D4F90
		public VisualElement visualElement
		{
			get
			{
				return this.m_CurrentElement;
			}
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x00003789 File Offset: 0x00001989
		public MeshWriteData DrawMesh(int vertexCount, int indexCount, Texture texture, Material material, MeshGenerationContext.MeshFlags flags)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001FF4 RID: 8180
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentElement;

		// Token: 0x04001FF5 RID: 8181
		private static readonly IntPtr NativeFieldInfoPtr_m_TextEntryIndex;

		// Token: 0x04001FF6 RID: 8182
		private static readonly IntPtr NativeFieldInfoPtr_m_DudVerts;

		// Token: 0x04001FF7 RID: 8183
		private static readonly IntPtr NativeFieldInfoPtr_m_DudIndices;

		// Token: 0x04001FF8 RID: 8184
		private static readonly IntPtr NativeFieldInfoPtr_m_MeshDataVerts;

		// Token: 0x04001FF9 RID: 8185
		private static readonly IntPtr NativeFieldInfoPtr_m_XFormClipPages;

		// Token: 0x04001FFA RID: 8186
		private static readonly IntPtr NativeFieldInfoPtr_m_IDs;

		// Token: 0x04001FFB RID: 8187
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x04001FFC RID: 8188
		private static readonly IntPtr NativeFieldInfoPtr_m_OpacityColorPages;

		// Token: 0x04001FFD RID: 8189
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshGenerationContext_0;

		// Token: 0x04001FFE RID: 8190
		private static readonly IntPtr NativeMethodInfoPtr_get_meshGenerationContext_Public_get_MeshGenerationContext_0;

		// Token: 0x04001FFF RID: 8191
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002000 RID: 8192
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Public_Void_VisualElement_UIRenderDevice_0;

		// Token: 0x04002001 RID: 8193
		private static readonly IntPtr NativeMethodInfoPtr_End_Public_Void_0;

		// Token: 0x04002002 RID: 8194
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002003 RID: 8195
		private static readonly IntPtr NativeMethodInfoPtr_DrawRectangle_Public_Virtual_Final_New_Void_RectangleParams_0;

		// Token: 0x04002004 RID: 8196
		private static readonly IntPtr NativeMethodInfoPtr_DrawImmediate_Public_Virtual_Final_New_Void_Action_Boolean_0;

		// Token: 0x04002005 RID: 8197
		private static readonly IntPtr NativeMethodInfoPtr_DrawText_Public_Virtual_Final_New_Void_TextParams_ITextHandle_Single_0;
	}
}
