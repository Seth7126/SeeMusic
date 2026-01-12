using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000247 RID: 583
	public class RequestCachePolicy : Object
	{
		// Token: 0x06002300 RID: 8960 RVA: 0x000ADBD4 File Offset: 0x000ABDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602327, XrefRangeEnd = 602328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RequestCachePolicy(RequestCacheLevel level)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCachePolicy.NativeMethodInfoPtr__ctor_Public_Void_RequestCacheLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x000ADC34 File Offset: 0x000ABE34
		public unsafe RequestCacheLevel Level
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCachePolicy.NativeMethodInfoPtr_get_Level_Public_get_RequestCacheLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000ADC84 File Offset: 0x000ABE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602328, XrefRangeEnd = 602334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RequestCachePolicy.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000ADCDC File Offset: 0x000ABEDC
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCachePolicy()
		{
			Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCachePolicy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr);
			RequestCachePolicy.NativeFieldInfoPtr_m_Level = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr, "m_Level");
			RequestCachePolicy.NativeMethodInfoPtr__ctor_Public_Void_RequestCacheLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr, 100667426);
			RequestCachePolicy.NativeMethodInfoPtr_get_Level_Public_get_RequestCacheLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr, 100667427);
			RequestCachePolicy.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCachePolicy>.NativeClassPtr, 100667428);
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCachePolicy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06002305 RID: 8965 RVA: 0x000ADD5C File Offset: 0x000ABF5C
		// (set) Token: 0x06002306 RID: 8966 RVA: 0x000ADD84 File Offset: 0x000ABF84
		public unsafe RequestCacheLevel m_Level
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCachePolicy.NativeFieldInfoPtr_m_Level);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCachePolicy.NativeFieldInfoPtr_m_Level)) = value;
			}
		}

		// Token: 0x04001B42 RID: 6978
		private static readonly IntPtr NativeFieldInfoPtr_m_Level;

		// Token: 0x04001B43 RID: 6979
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RequestCacheLevel_0;

		// Token: 0x04001B44 RID: 6980
		private static readonly IntPtr NativeMethodInfoPtr_get_Level_Public_get_RequestCacheLevel_0;

		// Token: 0x04001B45 RID: 6981
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
