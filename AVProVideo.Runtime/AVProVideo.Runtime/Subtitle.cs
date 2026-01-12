using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000088 RID: 136
	public class Subtitle : Object
	{
		// Token: 0x06000961 RID: 2401 RVA: 0x00031450 File Offset: 0x0002F650
		[CallerCount(0)]
		public unsafe bool IsBefore(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Subtitle.NativeMethodInfoPtr_IsBefore_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x000314B4 File Offset: 0x0002F6B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1061103, RefRangeEnd = 1061105, XrefRangeStart = 1061103, XrefRangeEnd = 1061103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Subtitle.NativeMethodInfoPtr_IsTime_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00031518 File Offset: 0x0002F718
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Subtitle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Subtitle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Subtitle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00031564 File Offset: 0x0002F764
		// Note: this type is marked as 'beforefieldinit'.
		static Subtitle()
		{
			Il2CppClassPointerStore<Subtitle>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "Subtitle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Subtitle>.NativeClassPtr);
			Subtitle.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, "index");
			Subtitle.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, "text");
			Subtitle.NativeFieldInfoPtr_timeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, "timeStart");
			Subtitle.NativeFieldInfoPtr_timeEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, "timeEnd");
			Subtitle.NativeMethodInfoPtr_IsBefore_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, 100664566);
			Subtitle.NativeMethodInfoPtr_IsTime_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, 100664567);
			Subtitle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Subtitle>.NativeClassPtr, 100664568);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public Subtitle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x00031620 File Offset: 0x0002F820
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x00031648 File Offset: 0x0002F848
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0003166C File Offset: 0x0002F86C
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x00031695 File Offset: 0x0002F895
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x000316BC File Offset: 0x0002F8BC
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public unsafe double timeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_timeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_timeStart)) = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x00031708 File Offset: 0x0002F908
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x00031730 File Offset: 0x0002F930
		public unsafe double timeEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_timeEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Subtitle.NativeFieldInfoPtr_timeEnd)) = value;
			}
		}

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeFieldInfoPtr_timeStart;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeFieldInfoPtr_timeEnd;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_IsBefore_Public_Boolean_Double_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_IsTime_Public_Boolean_Double_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
