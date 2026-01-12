using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000F7 RID: 247
	public class BootConfigData : Object
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x0000FC90 File Offset: 0x0000DE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754153, XrefRangeEnd = 754160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BootConfigData WrapBootConfigData(IntPtr nativeHandle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nativeHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BootConfigData.NativeMethodInfoPtr_WrapBootConfigData_Private_Static_BootConfigData_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BootConfigData>(intPtr3) : null;
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		// Note: this type is marked as 'beforefieldinit'.
		static BootConfigData()
		{
			Il2CppClassPointerStore<BootConfigData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "BootConfigData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BootConfigData>.NativeClassPtr);
			BootConfigData.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BootConfigData>.NativeClassPtr, "m_Ptr");
			BootConfigData.NativeMethodInfoPtr_WrapBootConfigData_Private_Static_BootConfigData_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BootConfigData>.NativeClassPtr, 100663597);
			BootConfigData.AppendDelegateField = IL2CPP.ResolveICall<BootConfigData.AppendDelegate>("UnityEngine.BootConfigData::Append");
			BootConfigData.SetDelegateField = IL2CPP.ResolveICall<BootConfigData.SetDelegate>("UnityEngine.BootConfigData::Set");
			BootConfigData.GetValueDelegateField = IL2CPP.ResolveICall<BootConfigData.GetValueDelegate>("UnityEngine.BootConfigData::GetValue");
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000039F2 File Offset: 0x00001BF2
		public BootConfigData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000FD74 File Offset: 0x0000DF74
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0000FD9C File Offset: 0x0000DF9C
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BootConfigData.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BootConfigData.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0000FDBD File Offset: 0x0000DFBD
		public void AddKey(string key)
		{
			this.Append(key, null);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		public string Get(string key)
		{
			return this.GetValue(key, 0);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		public string Get(string key, int index)
		{
			return this.GetValue(key, index);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000FE02 File Offset: 0x0000E002
		public void Append(string key, string value)
		{
			BootConfigData.AppendDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), IL2CPP.ManagedStringToIl2Cpp(value));
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000FE26 File Offset: 0x0000E026
		public void Set(string key, string value)
		{
			BootConfigData.SetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), IL2CPP.ManagedStringToIl2Cpp(value));
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000FE4C File Offset: 0x0000E04C
		public string GetValue(string key, int index)
		{
			IntPtr intPtr = BootConfigData.GetValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), index);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_WrapBootConfigData_Private_Static_BootConfigData_IntPtr_0;

		// Token: 0x04000335 RID: 821
		private static readonly BootConfigData.AppendDelegate AppendDelegateField;

		// Token: 0x04000336 RID: 822
		private static readonly BootConfigData.SetDelegate SetDelegateField;

		// Token: 0x04000337 RID: 823
		private static readonly BootConfigData.GetValueDelegate GetValueDelegateField;

		// Token: 0x020000F8 RID: 248
		// (Invoke) Token: 0x06000483 RID: 1155
		private delegate void AppendDelegate(IntPtr @this, IntPtr key, IntPtr value);

		// Token: 0x020000F9 RID: 249
		// (Invoke) Token: 0x06000485 RID: 1157
		private delegate void SetDelegate(IntPtr @this, IntPtr key, IntPtr value);

		// Token: 0x020000FA RID: 250
		// (Invoke) Token: 0x06000487 RID: 1159
		private delegate IntPtr GetValueDelegate(IntPtr @this, IntPtr key, int index);
	}
}
