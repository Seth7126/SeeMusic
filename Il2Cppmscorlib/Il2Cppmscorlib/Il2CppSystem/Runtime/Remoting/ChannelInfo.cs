using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200041F RID: 1055
	[Serializable]
	public class ChannelInfo : Object
	{
		// Token: 0x06003366 RID: 13158 RVA: 0x00120D1C File Offset: 0x0011EF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318653, XrefRangeEnd = 1318659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x00120D68 File Offset: 0x0011EF68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318670, RefRangeEnd = 1318672, XrefRangeStart = 1318659, XrefRangeEnd = 1318670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelInfo(Object remoteChannelData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(remoteChannelData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelInfo.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06003368 RID: 13160 RVA: 0x00120DCC File Offset: 0x0011EFCC
		public unsafe virtual Il2CppReferenceArray<Object> ChannelData
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelInfo.NativeMethodInfoPtr_get_ChannelData_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x00120E24 File Offset: 0x0011F024
		// Note: this type is marked as 'beforefieldinit'.
		static ChannelInfo()
		{
			Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ChannelInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr);
			ChannelInfo.NativeFieldInfoPtr_channelData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr, "channelData");
			ChannelInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr, 100670554);
			ChannelInfo.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr, 100670555);
			ChannelInfo.NativeMethodInfoPtr_get_ChannelData_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelInfo>.NativeClassPtr, 100670556);
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x0000215C File Offset: 0x0000035C
		public ChannelInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x00120EA4 File Offset: 0x0011F0A4
		// (set) Token: 0x0600336C RID: 13164 RVA: 0x00120ED8 File Offset: 0x0011F0D8
		public unsafe Il2CppReferenceArray<Object> channelData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelInfo.NativeFieldInfoPtr_channelData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelInfo.NativeFieldInfoPtr_channelData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002D29 RID: 11561
		private static readonly IntPtr NativeFieldInfoPtr_channelData;

		// Token: 0x04002D2A RID: 11562
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002D2B RID: 11563
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

		// Token: 0x04002D2C RID: 11564
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelData_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Object_0;
	}
}
