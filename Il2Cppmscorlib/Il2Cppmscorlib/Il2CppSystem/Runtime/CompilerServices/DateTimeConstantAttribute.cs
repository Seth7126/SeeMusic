using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200056D RID: 1389
	[Serializable]
	public sealed class DateTimeConstantAttribute : CustomConstantAttribute
	{
		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06004317 RID: 17175 RVA: 0x0016AFEC File Offset: 0x001691EC
		public unsafe override Object Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336231, XrefRangeEnd = 1336234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeConstantAttribute.NativeMethodInfoPtr_get_Value_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004318 RID: 17176 RVA: 0x0016B044 File Offset: 0x00169244
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeConstantAttribute()
		{
			Il2CppClassPointerStore<DateTimeConstantAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "DateTimeConstantAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeConstantAttribute>.NativeClassPtr);
			DateTimeConstantAttribute.NativeFieldInfoPtr__date = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeConstantAttribute>.NativeClassPtr, "_date");
			DateTimeConstantAttribute.NativeMethodInfoPtr_get_Value_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeConstantAttribute>.NativeClassPtr, 100672217);
		}

		// Token: 0x06004319 RID: 17177 RVA: 0x0016B09C File Offset: 0x0016929C
		public DateTimeConstantAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x0600431A RID: 17178 RVA: 0x0016B0A8 File Offset: 0x001692A8
		// (set) Token: 0x0600431B RID: 17179 RVA: 0x0016B0D0 File Offset: 0x001692D0
		public unsafe DateTime _date
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeConstantAttribute.NativeFieldInfoPtr__date);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeConstantAttribute.NativeFieldInfoPtr__date)) = value;
			}
		}

		// Token: 0x04003837 RID: 14391
		private static readonly IntPtr NativeFieldInfoPtr__date;

		// Token: 0x04003838 RID: 14392
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_Object_0;
	}
}
