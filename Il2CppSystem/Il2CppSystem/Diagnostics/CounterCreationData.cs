using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200036B RID: 875
	[Serializable]
	public class CounterCreationData : Object
	{
		// Token: 0x06003248 RID: 12872 RVA: 0x000FF02C File Offset: 0x000FD22C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619413, XrefRangeEnd = 619416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterCreationData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x000FF078 File Offset: 0x000FD278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619416, XrefRangeEnd = 619419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterCreationData(string counterName, string counterHelp, PerformanceCounterType counterType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(counterName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(counterHelp);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref counterType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr__ctor_Public_Void_String_String_PerformanceCounterType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x000FF108 File Offset: 0x000FD308
		// (set) Token: 0x0600324B RID: 12875 RVA: 0x000FF154 File Offset: 0x000FD354
		public unsafe string CounterHelp
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619419, XrefRangeEnd = 619422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr_get_CounterHelp_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619422, XrefRangeEnd = 619425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr_set_CounterHelp_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x0600324C RID: 12876 RVA: 0x000FF1B0 File Offset: 0x000FD3B0
		// (set) Token: 0x0600324D RID: 12877 RVA: 0x000FF1FC File Offset: 0x000FD3FC
		public unsafe string CounterName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619425, XrefRangeEnd = 619428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr_get_CounterName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619428, XrefRangeEnd = 619431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr_set_CounterName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x000FF258 File Offset: 0x000FD458
		// (set) Token: 0x0600324F RID: 12879 RVA: 0x000FF2A8 File Offset: 0x000FD4A8
		public unsafe PerformanceCounterType CounterType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619431, XrefRangeEnd = 619434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr_get_CounterType_Public_get_PerformanceCounterType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619434, XrefRangeEnd = 619437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationData.NativeMethodInfoPtr_set_CounterType_Public_set_Void_PerformanceCounterType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x000FF2FC File Offset: 0x000FD4FC
		// Note: this type is marked as 'beforefieldinit'.
		static CounterCreationData()
		{
			Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "CounterCreationData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr);
			CounterCreationData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669441);
			CounterCreationData.NativeMethodInfoPtr__ctor_Public_Void_String_String_PerformanceCounterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669442);
			CounterCreationData.NativeMethodInfoPtr_get_CounterHelp_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669443);
			CounterCreationData.NativeMethodInfoPtr_set_CounterHelp_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669444);
			CounterCreationData.NativeMethodInfoPtr_get_CounterName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669445);
			CounterCreationData.NativeMethodInfoPtr_set_CounterName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669446);
			CounterCreationData.NativeMethodInfoPtr_get_CounterType_Public_get_PerformanceCounterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669447);
			CounterCreationData.NativeMethodInfoPtr_set_CounterType_Public_set_Void_PerformanceCounterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationData>.NativeClassPtr, 100669448);
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x0000257C File Offset: 0x0000077C
		public CounterCreationData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040026DC RID: 9948
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040026DD RID: 9949
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_PerformanceCounterType_0;

		// Token: 0x040026DE RID: 9950
		private static readonly IntPtr NativeMethodInfoPtr_get_CounterHelp_Public_get_String_0;

		// Token: 0x040026DF RID: 9951
		private static readonly IntPtr NativeMethodInfoPtr_set_CounterHelp_Public_set_Void_String_0;

		// Token: 0x040026E0 RID: 9952
		private static readonly IntPtr NativeMethodInfoPtr_get_CounterName_Public_get_String_0;

		// Token: 0x040026E1 RID: 9953
		private static readonly IntPtr NativeMethodInfoPtr_set_CounterName_Public_set_Void_String_0;

		// Token: 0x040026E2 RID: 9954
		private static readonly IntPtr NativeMethodInfoPtr_get_CounterType_Public_get_PerformanceCounterType_0;

		// Token: 0x040026E3 RID: 9955
		private static readonly IntPtr NativeMethodInfoPtr_set_CounterType_Public_set_Void_PerformanceCounterType_0;
	}
}
