using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public sealed class SerializableProjectConfiguration : ValueType
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002FF4 File Offset: 0x000011F4
		public unsafe static SerializableProjectConfiguration Empty
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1184377, RefRangeEnd = 1184379, XrefRangeStart = 1184369, XrefRangeEnd = 1184377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableProjectConfiguration.NativeMethodInfoPtr_get_Empty_Public_Static_get_SerializableProjectConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SerializableProjectConfiguration(intPtr);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003030 File Offset: 0x00001230
		// Note: this type is marked as 'beforefieldinit'.
		static SerializableProjectConfiguration()
		{
			Il2CppClassPointerStore<SerializableProjectConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "SerializableProjectConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializableProjectConfiguration>.NativeClassPtr);
			SerializableProjectConfiguration.NativeFieldInfoPtr_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializableProjectConfiguration>.NativeClassPtr, "Keys");
			SerializableProjectConfiguration.NativeFieldInfoPtr_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializableProjectConfiguration>.NativeClassPtr, "Values");
			SerializableProjectConfiguration.NativeMethodInfoPtr_get_Empty_Public_Static_get_SerializableProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableProjectConfiguration>.NativeClassPtr, 100663323);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000309C File Offset: 0x0000129C
		public SerializableProjectConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000030A5 File Offset: 0x000012A5
		public SerializableProjectConfiguration()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializableProjectConfiguration>.NativeClassPtr))
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000030B8 File Offset: 0x000012B8
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000030EC File Offset: 0x000012EC
		public unsafe Il2CppStringArray Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableProjectConfiguration.NativeFieldInfoPtr_Keys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableProjectConfiguration.NativeFieldInfoPtr_Keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003114 File Offset: 0x00001314
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00003148 File Offset: 0x00001348
		public unsafe Il2CppReferenceArray<ConfigurationEntry> Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableProjectConfiguration.NativeFieldInfoPtr_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ConfigurationEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableProjectConfiguration.NativeFieldInfoPtr_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_Keys;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_Values;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_get_Empty_Public_Static_get_SerializableProjectConfiguration_0;
	}
}
