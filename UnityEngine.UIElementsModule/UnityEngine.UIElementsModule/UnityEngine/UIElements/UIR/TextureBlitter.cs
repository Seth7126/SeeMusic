using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000320 RID: 800
	public class TextureBlitter : Object
	{
		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002A48 RID: 10824 RVA: 0x000C6CD8 File Offset: 0x000C4ED8
		// (set) Token: 0x06002A49 RID: 10825 RVA: 0x000C6D28 File Offset: 0x000C4F28
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000C6D7C File Offset: 0x000C4F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667737, RefRangeEnd = 667738, XrefRangeStart = 667733, XrefRangeEnd = 667737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x000C6DC0 File Offset: 0x000C4FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667738, XrefRangeEnd = 667743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextureBlitter.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000C6E20 File Offset: 0x000C5020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667756, RefRangeEnd = 667757, XrefRangeStart = 667743, XrefRangeEnd = 667756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureBlitter(int capacity = 512)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x000C6E80 File Offset: 0x000C5080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667764, RefRangeEnd = 667765, XrefRangeStart = 667757, XrefRangeEnd = 667764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueBlit(Texture src, RectInt srcRect, Vector2Int dstPos, bool addBorder, Color tint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcRect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_QueueBlit_Public_Void_Texture_RectInt_Vector2Int_Boolean_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x000C6F28 File Offset: 0x000C5128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667770, RefRangeEnd = 667771, XrefRangeStart = 667765, XrefRangeEnd = 667770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BlitOneNow(RenderTexture dst, Texture src, RectInt srcRect, Vector2Int dstPos, bool addBorder, Color tint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstPos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_BlitOneNow_Public_Void_RenderTexture_Texture_RectInt_Vector2Int_Boolean_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x000C6FE8 File Offset: 0x000C51E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667778, RefRangeEnd = 667779, XrefRangeStart = 667771, XrefRangeEnd = 667778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Commit(RenderTexture dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dst);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_Commit_Public_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x000C7044 File Offset: 0x000C5244
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667813, RefRangeEnd = 667815, XrefRangeStart = 667779, XrefRangeEnd = 667813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginBlit(RenderTexture dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dst);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_BeginBlit_Private_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000C70A0 File Offset: 0x000C52A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667859, RefRangeEnd = 667861, XrefRangeStart = 667815, XrefRangeEnd = 667859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoBlit(IList<TextureBlitter.BlitInfo> blitInfos, int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(blitInfos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_DoBlit_Private_Void_IList_1_BlitInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x000C710C File Offset: 0x000C530C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667871, RefRangeEnd = 667873, XrefRangeStart = 667861, XrefRangeEnd = 667871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndBlit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureBlitter.NativeMethodInfoPtr_EndBlit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x000C7150 File Offset: 0x000C5350
		// Note: this type is marked as 'beforefieldinit'.
		static TextureBlitter()
		{
			Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "TextureBlitter");
			TextureBlitter.NativeFieldInfoPtr_k_TextureIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "k_TextureIds");
			TextureBlitter.NativeFieldInfoPtr_s_CommitSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "s_CommitSampler");
			TextureBlitter.NativeFieldInfoPtr_m_SingleBlit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "m_SingleBlit");
			TextureBlitter.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "m_BlitMaterial");
			TextureBlitter.NativeFieldInfoPtr_m_Properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "m_Properties");
			TextureBlitter.NativeFieldInfoPtr_m_Viewport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "m_Viewport");
			TextureBlitter.NativeFieldInfoPtr_m_PrevRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "m_PrevRT");
			TextureBlitter.NativeFieldInfoPtr_m_PendingBlits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "m_PendingBlits");
			TextureBlitter.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "<disposed>k__BackingField");
			TextureBlitter.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668130);
			TextureBlitter.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668131);
			TextureBlitter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668132);
			TextureBlitter.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668133);
			TextureBlitter.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668135);
			TextureBlitter.NativeMethodInfoPtr_QueueBlit_Public_Void_Texture_RectInt_Vector2Int_Boolean_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668136);
			TextureBlitter.NativeMethodInfoPtr_BlitOneNow_Public_Void_RenderTexture_Texture_RectInt_Vector2Int_Boolean_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668137);
			TextureBlitter.NativeMethodInfoPtr_Commit_Public_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668138);
			TextureBlitter.NativeMethodInfoPtr_BeginBlit_Private_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668139);
			TextureBlitter.NativeMethodInfoPtr_DoBlit_Private_Void_IList_1_BlitInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668140);
			TextureBlitter.NativeMethodInfoPtr_EndBlit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, 100668141);
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x000022B4 File Offset: 0x000004B4
		public TextureBlitter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x000C7308 File Offset: 0x000C5508
		// (set) Token: 0x06002A56 RID: 10838 RVA: 0x000C7333 File Offset: 0x000C5533
		public unsafe static Il2CppStructArray<int> k_TextureIds
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureBlitter.NativeFieldInfoPtr_k_TextureIds, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureBlitter.NativeFieldInfoPtr_k_TextureIds, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002A57 RID: 10839 RVA: 0x000C7348 File Offset: 0x000C5548
		// (set) Token: 0x06002A58 RID: 10840 RVA: 0x000C7366 File Offset: 0x000C5566
		public unsafe static ProfilerMarker s_CommitSampler
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TextureBlitter.NativeFieldInfoPtr_s_CommitSampler, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureBlitter.NativeFieldInfoPtr_s_CommitSampler, (void*)(&value));
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002A59 RID: 10841 RVA: 0x000C7378 File Offset: 0x000C5578
		// (set) Token: 0x06002A5A RID: 10842 RVA: 0x000C73AC File Offset: 0x000C55AC
		public unsafe Il2CppReferenceArray<TextureBlitter.BlitInfo> m_SingleBlit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_SingleBlit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextureBlitter.BlitInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_SingleBlit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002A5B RID: 10843 RVA: 0x000C73D4 File Offset: 0x000C55D4
		// (set) Token: 0x06002A5C RID: 10844 RVA: 0x000C7408 File Offset: 0x000C5608
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x000C7430 File Offset: 0x000C5630
		// (set) Token: 0x06002A5E RID: 10846 RVA: 0x000C7464 File Offset: 0x000C5664
		public unsafe MaterialPropertyBlock m_Properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_Properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_Properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002A5F RID: 10847 RVA: 0x000C748C File Offset: 0x000C568C
		// (set) Token: 0x06002A60 RID: 10848 RVA: 0x000C74B4 File Offset: 0x000C56B4
		public unsafe RectInt m_Viewport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_Viewport);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_Viewport)) = value;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002A61 RID: 10849 RVA: 0x000C74D8 File Offset: 0x000C56D8
		// (set) Token: 0x06002A62 RID: 10850 RVA: 0x000C750C File Offset: 0x000C570C
		public unsafe RenderTexture m_PrevRT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_PrevRT);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_PrevRT), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000C7534 File Offset: 0x000C5734
		// (set) Token: 0x06002A64 RID: 10852 RVA: 0x000C7568 File Offset: 0x000C5768
		public unsafe List<TextureBlitter.BlitInfo> m_PendingBlits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_PendingBlits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TextureBlitter.BlitInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_m_PendingBlits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x000C7590 File Offset: 0x000C5790
		// (set) Token: 0x06002A66 RID: 10854 RVA: 0x000C75B8 File Offset: 0x000C57B8
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x000C75D9 File Offset: 0x000C57D9
		public int queueLength
		{
			get
			{
				return this.m_PendingBlits.Count;
			}
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x000C75E6 File Offset: 0x000C57E6
		public void Reset()
		{
			this.m_PendingBlits.Clear();
		}

		// Token: 0x04001D95 RID: 7573
		private static readonly IntPtr NativeFieldInfoPtr_k_TextureIds;

		// Token: 0x04001D96 RID: 7574
		private static readonly IntPtr NativeFieldInfoPtr_s_CommitSampler;

		// Token: 0x04001D97 RID: 7575
		private static readonly IntPtr NativeFieldInfoPtr_m_SingleBlit;

		// Token: 0x04001D98 RID: 7576
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x04001D99 RID: 7577
		private static readonly IntPtr NativeFieldInfoPtr_m_Properties;

		// Token: 0x04001D9A RID: 7578
		private static readonly IntPtr NativeFieldInfoPtr_m_Viewport;

		// Token: 0x04001D9B RID: 7579
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevRT;

		// Token: 0x04001D9C RID: 7580
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingBlits;

		// Token: 0x04001D9D RID: 7581
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001D9E RID: 7582
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001D9F RID: 7583
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001DA0 RID: 7584
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001DA1 RID: 7585
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001DA2 RID: 7586
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04001DA3 RID: 7587
		private static readonly IntPtr NativeMethodInfoPtr_QueueBlit_Public_Void_Texture_RectInt_Vector2Int_Boolean_Color_0;

		// Token: 0x04001DA4 RID: 7588
		private static readonly IntPtr NativeMethodInfoPtr_BlitOneNow_Public_Void_RenderTexture_Texture_RectInt_Vector2Int_Boolean_Color_0;

		// Token: 0x04001DA5 RID: 7589
		private static readonly IntPtr NativeMethodInfoPtr_Commit_Public_Void_RenderTexture_0;

		// Token: 0x04001DA6 RID: 7590
		private static readonly IntPtr NativeMethodInfoPtr_BeginBlit_Private_Void_RenderTexture_0;

		// Token: 0x04001DA7 RID: 7591
		private static readonly IntPtr NativeMethodInfoPtr_DoBlit_Private_Void_IList_1_BlitInfo_Int32_0;

		// Token: 0x04001DA8 RID: 7592
		private static readonly IntPtr NativeMethodInfoPtr_EndBlit_Private_Void_0;

		// Token: 0x02000321 RID: 801
		public sealed class BlitInfo : ValueType
		{
			// Token: 0x06002A69 RID: 10857 RVA: 0x000C75F8 File Offset: 0x000C57F8
			// Note: this type is marked as 'beforefieldinit'.
			static BlitInfo()
			{
				Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextureBlitter>.NativeClassPtr, "BlitInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr);
				TextureBlitter.BlitInfo.NativeFieldInfoPtr_src = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr, "src");
				TextureBlitter.BlitInfo.NativeFieldInfoPtr_srcRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr, "srcRect");
				TextureBlitter.BlitInfo.NativeFieldInfoPtr_dstPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr, "dstPos");
				TextureBlitter.BlitInfo.NativeFieldInfoPtr_border = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr, "border");
				TextureBlitter.BlitInfo.NativeFieldInfoPtr_tint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr, "tint");
			}

			// Token: 0x06002A6A RID: 10858 RVA: 0x0000679C File Offset: 0x0000499C
			public BlitInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002A6B RID: 10859 RVA: 0x000C7687 File Offset: 0x000C5887
			public BlitInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureBlitter.BlitInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000D3E RID: 3390
			// (get) Token: 0x06002A6C RID: 10860 RVA: 0x000C769C File Offset: 0x000C589C
			// (set) Token: 0x06002A6D RID: 10861 RVA: 0x000C76D0 File Offset: 0x000C58D0
			public unsafe Texture src
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_src);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_src), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D3F RID: 3391
			// (get) Token: 0x06002A6E RID: 10862 RVA: 0x000C76F8 File Offset: 0x000C58F8
			// (set) Token: 0x06002A6F RID: 10863 RVA: 0x000C7720 File Offset: 0x000C5920
			public unsafe RectInt srcRect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_srcRect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_srcRect)) = value;
				}
			}

			// Token: 0x17000D40 RID: 3392
			// (get) Token: 0x06002A70 RID: 10864 RVA: 0x000C7744 File Offset: 0x000C5944
			// (set) Token: 0x06002A71 RID: 10865 RVA: 0x000C776C File Offset: 0x000C596C
			public unsafe Vector2Int dstPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_dstPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_dstPos)) = value;
				}
			}

			// Token: 0x17000D41 RID: 3393
			// (get) Token: 0x06002A72 RID: 10866 RVA: 0x000C7790 File Offset: 0x000C5990
			// (set) Token: 0x06002A73 RID: 10867 RVA: 0x000C77B8 File Offset: 0x000C59B8
			public unsafe int border
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_border);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_border)) = value;
				}
			}

			// Token: 0x17000D42 RID: 3394
			// (get) Token: 0x06002A74 RID: 10868 RVA: 0x000C77DC File Offset: 0x000C59DC
			// (set) Token: 0x06002A75 RID: 10869 RVA: 0x000C7804 File Offset: 0x000C5A04
			public unsafe Color tint
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_tint);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureBlitter.BlitInfo.NativeFieldInfoPtr_tint)) = value;
				}
			}

			// Token: 0x04001DA9 RID: 7593
			private static readonly IntPtr NativeFieldInfoPtr_src;

			// Token: 0x04001DAA RID: 7594
			private static readonly IntPtr NativeFieldInfoPtr_srcRect;

			// Token: 0x04001DAB RID: 7595
			private static readonly IntPtr NativeFieldInfoPtr_dstPos;

			// Token: 0x04001DAC RID: 7596
			private static readonly IntPtr NativeFieldInfoPtr_border;

			// Token: 0x04001DAD RID: 7597
			private static readonly IntPtr NativeFieldInfoPtr_tint;
		}
	}
}
