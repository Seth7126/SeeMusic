using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VLB_Samples
{
	// Token: 0x02000037 RID: 55
	public class FeaturesNotSupportedMessage : MonoBehaviour
	{
		// Token: 0x06000352 RID: 850 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031803, XrefRangeEnd = 1031812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeaturesNotSupportedMessage.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000EE10 File Offset: 0x0000D010
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FeaturesNotSupportedMessage()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FeaturesNotSupportedMessage>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeaturesNotSupportedMessage.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000EE5C File Offset: 0x0000D05C
		// Note: this type is marked as 'beforefieldinit'.
		static FeaturesNotSupportedMessage()
		{
			Il2CppClassPointerStore<FeaturesNotSupportedMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB_Samples", "FeaturesNotSupportedMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FeaturesNotSupportedMessage>.NativeClassPtr);
			FeaturesNotSupportedMessage.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeaturesNotSupportedMessage>.NativeClassPtr, 100663579);
			FeaturesNotSupportedMessage.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeaturesNotSupportedMessage>.NativeClassPtr, 100663580);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002F80 File Offset: 0x00001180
		public FeaturesNotSupportedMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
