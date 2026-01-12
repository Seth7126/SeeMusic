using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020002FC RID: 764
	public class GradientSettingsAtlas : Object
	{
		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x060027F7 RID: 10231 RVA: 0x000BBF9C File Offset: 0x000BA19C
		public unsafe int length
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_get_length_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x060027F8 RID: 10232 RVA: 0x000BBFEC File Offset: 0x000BA1EC
		// (set) Token: 0x060027F9 RID: 10233 RVA: 0x000BC03C File Offset: 0x000BA23C
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x000BC090 File Offset: 0x000BA290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665206, RefRangeEnd = 665207, XrefRangeStart = 665202, XrefRangeEnd = 665206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x000BC0D4 File Offset: 0x000BA2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665207, XrefRangeEnd = 665211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientSettingsAtlas.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x000BC134 File Offset: 0x000BA334
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665221, RefRangeEnd = 665222, XrefRangeStart = 665211, XrefRangeEnd = 665221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientSettingsAtlas(int length = 4096)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x000BC194 File Offset: 0x000BA394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665222, XrefRangeEnd = 665231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x000BC1D8 File Offset: 0x000BA3D8
		public unsafe Texture2D atlas
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_get_atlas_Public_get_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x000BC230 File Offset: 0x000BA430
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665236, RefRangeEnd = 665237, XrefRangeStart = 665231, XrefRangeEnd = 665236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Alloc Add(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_Add_Public_Alloc_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Alloc(intPtr);
			}
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x000BC290 File Offset: 0x000BA490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665265, RefRangeEnd = 665266, XrefRangeStart = 665237, XrefRangeEnd = 665265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(Alloc alloc, Il2CppStructArray<GradientSettings> settings, GradientRemap remap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alloc));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_Write_Public_Void_Alloc_Il2CppStructArray_1_GradientSettings_GradientRemap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x000BC320 File Offset: 0x000BA520
		// (set) Token: 0x06002802 RID: 10242 RVA: 0x000BC370 File Offset: 0x000BA570
		public unsafe bool MustCommit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_get_MustCommit_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_set_MustCommit_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x000BC3C4 File Offset: 0x000BA5C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665288, RefRangeEnd = 665289, XrefRangeStart = 665266, XrefRangeEnd = 665288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Commit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_Commit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x000BC408 File Offset: 0x000BA608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665289, XrefRangeEnd = 665309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareAtlas()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.NativeMethodInfoPtr_PrepareAtlas_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x000BC44C File Offset: 0x000BA64C
		// Note: this type is marked as 'beforefieldinit'.
		static GradientSettingsAtlas()
		{
			Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "GradientSettingsAtlas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr);
			GradientSettingsAtlas.NativeFieldInfoPtr_s_MarkerWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "s_MarkerWrite");
			GradientSettingsAtlas.NativeFieldInfoPtr_s_MarkerCommit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "s_MarkerCommit");
			GradientSettingsAtlas.NativeFieldInfoPtr_m_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "m_Length");
			GradientSettingsAtlas.NativeFieldInfoPtr_m_ElemWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "m_ElemWidth");
			GradientSettingsAtlas.NativeFieldInfoPtr_m_Allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "m_Allocator");
			GradientSettingsAtlas.NativeFieldInfoPtr_m_Atlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "m_Atlas");
			GradientSettingsAtlas.NativeFieldInfoPtr_m_RawAtlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "m_RawAtlas");
			GradientSettingsAtlas.NativeFieldInfoPtr_s_TextureCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "s_TextureCounter");
			GradientSettingsAtlas.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "<disposed>k__BackingField");
			GradientSettingsAtlas.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "<MustCommit>k__BackingField");
			GradientSettingsAtlas.NativeMethodInfoPtr_get_length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667943);
			GradientSettingsAtlas.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667944);
			GradientSettingsAtlas.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667945);
			GradientSettingsAtlas.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667946);
			GradientSettingsAtlas.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667947);
			GradientSettingsAtlas.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667948);
			GradientSettingsAtlas.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667949);
			GradientSettingsAtlas.NativeMethodInfoPtr_get_atlas_Public_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667950);
			GradientSettingsAtlas.NativeMethodInfoPtr_Add_Public_Alloc_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667951);
			GradientSettingsAtlas.NativeMethodInfoPtr_Write_Public_Void_Alloc_Il2CppStructArray_1_GradientSettings_GradientRemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667952);
			GradientSettingsAtlas.NativeMethodInfoPtr_get_MustCommit_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667953);
			GradientSettingsAtlas.NativeMethodInfoPtr_set_MustCommit_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667954);
			GradientSettingsAtlas.NativeMethodInfoPtr_Commit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667955);
			GradientSettingsAtlas.NativeMethodInfoPtr_PrepareAtlas_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, 100667956);
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x000022B4 File Offset: 0x000004B4
		public GradientSettingsAtlas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x000BC65C File Offset: 0x000BA85C
		// (set) Token: 0x06002808 RID: 10248 RVA: 0x000BC67A File Offset: 0x000BA87A
		public unsafe static ProfilerMarker s_MarkerWrite
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(GradientSettingsAtlas.NativeFieldInfoPtr_s_MarkerWrite, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GradientSettingsAtlas.NativeFieldInfoPtr_s_MarkerWrite, (void*)(&value));
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x000BC68C File Offset: 0x000BA88C
		// (set) Token: 0x0600280A RID: 10250 RVA: 0x000BC6AA File Offset: 0x000BA8AA
		public unsafe static ProfilerMarker s_MarkerCommit
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(GradientSettingsAtlas.NativeFieldInfoPtr_s_MarkerCommit, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GradientSettingsAtlas.NativeFieldInfoPtr_s_MarkerCommit, (void*)(&value));
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x000BC6BC File Offset: 0x000BA8BC
		// (set) Token: 0x0600280C RID: 10252 RVA: 0x000BC6E4 File Offset: 0x000BA8E4
		public unsafe int m_Length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_Length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_Length)) = value;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x000BC708 File Offset: 0x000BA908
		// (set) Token: 0x0600280E RID: 10254 RVA: 0x000BC730 File Offset: 0x000BA930
		public unsafe int m_ElemWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_ElemWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_ElemWidth)) = value;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x000BC754 File Offset: 0x000BA954
		// (set) Token: 0x06002810 RID: 10256 RVA: 0x000BC788 File Offset: 0x000BA988
		public unsafe BestFitAllocator m_Allocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_Allocator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_Allocator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x000BC7B0 File Offset: 0x000BA9B0
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x000BC7E4 File Offset: 0x000BA9E4
		public unsafe Texture2D m_Atlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_Atlas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_Atlas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000BC80C File Offset: 0x000BAA0C
		// (set) Token: 0x06002814 RID: 10260 RVA: 0x000BC83E File Offset: 0x000BAA3E
		public GradientSettingsAtlas.RawTexture m_RawAtlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_RawAtlas);
				return new GradientSettingsAtlas.RawTexture(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_m_RawAtlas), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x000BC874 File Offset: 0x000BAA74
		// (set) Token: 0x06002816 RID: 10262 RVA: 0x000BC892 File Offset: 0x000BAA92
		public unsafe static int s_TextureCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GradientSettingsAtlas.NativeFieldInfoPtr_s_TextureCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GradientSettingsAtlas.NativeFieldInfoPtr_s_TextureCounter, (void*)(&value));
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x000BC8A4 File Offset: 0x000BAAA4
		// (set) Token: 0x06002818 RID: 10264 RVA: 0x000BC8CC File Offset: 0x000BAACC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x000BC8F0 File Offset: 0x000BAAF0
		// (set) Token: 0x0600281A RID: 10266 RVA: 0x000BC918 File Offset: 0x000BAB18
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x000BC93C File Offset: 0x000BAB3C
		public void Remove(Alloc alloc)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				this.m_Allocator.Free(alloc);
			}
		}

		// Token: 0x04001BCB RID: 7115
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerWrite;

		// Token: 0x04001BCC RID: 7116
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerCommit;

		// Token: 0x04001BCD RID: 7117
		private static readonly IntPtr NativeFieldInfoPtr_m_Length;

		// Token: 0x04001BCE RID: 7118
		private static readonly IntPtr NativeFieldInfoPtr_m_ElemWidth;

		// Token: 0x04001BCF RID: 7119
		private static readonly IntPtr NativeFieldInfoPtr_m_Allocator;

		// Token: 0x04001BD0 RID: 7120
		private static readonly IntPtr NativeFieldInfoPtr_m_Atlas;

		// Token: 0x04001BD1 RID: 7121
		private static readonly IntPtr NativeFieldInfoPtr_m_RawAtlas;

		// Token: 0x04001BD2 RID: 7122
		private static readonly IntPtr NativeFieldInfoPtr_s_TextureCounter;

		// Token: 0x04001BD3 RID: 7123
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001BD4 RID: 7124
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001BD5 RID: 7125
		private static readonly IntPtr NativeMethodInfoPtr_get_length_Internal_get_Int32_0;

		// Token: 0x04001BD6 RID: 7126
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001BD7 RID: 7127
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001BD8 RID: 7128
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001BD9 RID: 7129
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001BDA RID: 7130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04001BDB RID: 7131
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04001BDC RID: 7132
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Public_get_Texture2D_0;

		// Token: 0x04001BDD RID: 7133
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Alloc_Int32_0;

		// Token: 0x04001BDE RID: 7134
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_Alloc_Il2CppStructArray_1_GradientSettings_GradientRemap_0;

		// Token: 0x04001BDF RID: 7135
		private static readonly IntPtr NativeMethodInfoPtr_get_MustCommit_Public_get_Boolean_0;

		// Token: 0x04001BE0 RID: 7136
		private static readonly IntPtr NativeMethodInfoPtr_set_MustCommit_Private_set_Void_Boolean_0;

		// Token: 0x04001BE1 RID: 7137
		private static readonly IntPtr NativeMethodInfoPtr_Commit_Public_Void_0;

		// Token: 0x04001BE2 RID: 7138
		private static readonly IntPtr NativeMethodInfoPtr_PrepareAtlas_Private_Void_0;

		// Token: 0x020002FD RID: 765
		public sealed class RawTexture : ValueType
		{
			// Token: 0x0600281C RID: 10268 RVA: 0x000BC96C File Offset: 0x000BAB6C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 665199, RefRangeEnd = 665201, XrefRangeStart = 665199, XrefRangeEnd = 665199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteRawInt2Packed(int v0, int v1, int destX, int destY)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref v0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destX;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destY;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.RawTexture.NativeMethodInfoPtr_WriteRawInt2Packed_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600281D RID: 10269 RVA: 0x000BCA00 File Offset: 0x000BAC00
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 665201, RefRangeEnd = 665202, XrefRangeStart = 665201, XrefRangeEnd = 665201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteRawFloat4Packed(float f0, float f1, float f2, float f3, int destX, int destY)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref f0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f2;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f3;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destX;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destY;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientSettingsAtlas.RawTexture.NativeMethodInfoPtr_WriteRawFloat4Packed_Public_Void_Single_Single_Single_Single_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600281E RID: 10270 RVA: 0x000BCAB8 File Offset: 0x000BACB8
			// Note: this type is marked as 'beforefieldinit'.
			static RawTexture()
			{
				Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GradientSettingsAtlas>.NativeClassPtr, "RawTexture");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr);
				GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_rgba = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, "rgba");
				GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, "width");
				GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, "height");
				GradientSettingsAtlas.RawTexture.NativeMethodInfoPtr_WriteRawInt2Packed_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, 100667958);
				GradientSettingsAtlas.RawTexture.NativeMethodInfoPtr_WriteRawFloat4Packed_Public_Void_Single_Single_Single_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr, 100667959);
			}

			// Token: 0x0600281F RID: 10271 RVA: 0x0000679C File Offset: 0x0000499C
			public RawTexture(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002820 RID: 10272 RVA: 0x000BCB47 File Offset: 0x000BAD47
			public RawTexture()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GradientSettingsAtlas.RawTexture>.NativeClassPtr))
			{
			}

			// Token: 0x17000C7D RID: 3197
			// (get) Token: 0x06002821 RID: 10273 RVA: 0x000BCB5C File Offset: 0x000BAD5C
			// (set) Token: 0x06002822 RID: 10274 RVA: 0x000BCB90 File Offset: 0x000BAD90
			public unsafe Il2CppStructArray<Color32> rgba
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_rgba);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_rgba), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C7E RID: 3198
			// (get) Token: 0x06002823 RID: 10275 RVA: 0x000BCBB8 File Offset: 0x000BADB8
			// (set) Token: 0x06002824 RID: 10276 RVA: 0x000BCBE0 File Offset: 0x000BADE0
			public unsafe int width
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_width);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_width)) = value;
				}
			}

			// Token: 0x17000C7F RID: 3199
			// (get) Token: 0x06002825 RID: 10277 RVA: 0x000BCC04 File Offset: 0x000BAE04
			// (set) Token: 0x06002826 RID: 10278 RVA: 0x000BCC2C File Offset: 0x000BAE2C
			public unsafe int height
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_height);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientSettingsAtlas.RawTexture.NativeFieldInfoPtr_height)) = value;
				}
			}

			// Token: 0x04001BE3 RID: 7139
			private static readonly IntPtr NativeFieldInfoPtr_rgba;

			// Token: 0x04001BE4 RID: 7140
			private static readonly IntPtr NativeFieldInfoPtr_width;

			// Token: 0x04001BE5 RID: 7141
			private static readonly IntPtr NativeFieldInfoPtr_height;

			// Token: 0x04001BE6 RID: 7142
			private static readonly IntPtr NativeMethodInfoPtr_WriteRawInt2Packed_Public_Void_Int32_Int32_Int32_Int32_0;

			// Token: 0x04001BE7 RID: 7143
			private static readonly IntPtr NativeMethodInfoPtr_WriteRawFloat4Packed_Public_Void_Single_Single_Single_Single_Int32_Int32_0;
		}
	}
}
