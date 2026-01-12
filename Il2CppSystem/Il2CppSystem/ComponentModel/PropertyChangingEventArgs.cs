using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002DD RID: 733
	public class PropertyChangingEventArgs : EventArgs
	{
		// Token: 0x06002A24 RID: 10788 RVA: 0x000D2F74 File Offset: 0x000D1174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 610498, RefRangeEnd = 610499, XrefRangeStart = 610493, XrefRangeEnd = 610498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyChangingEventArgs(string propertyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyChangingEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyChangingEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000D2FD8 File Offset: 0x000D11D8
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyChangingEventArgs()
		{
			Il2CppClassPointerStore<PropertyChangingEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "PropertyChangingEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyChangingEventArgs>.NativeClassPtr);
			PropertyChangingEventArgs.NativeFieldInfoPtr__propertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyChangingEventArgs>.NativeClassPtr, "_propertyName");
			PropertyChangingEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyChangingEventArgs>.NativeClassPtr, 100668355);
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x00031148 File Offset: 0x0002F348
		public PropertyChangingEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000D3030 File Offset: 0x000D1230
		// (set) Token: 0x06002A28 RID: 10792 RVA: 0x000D3059 File Offset: 0x000D1259
		public unsafe string _propertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyChangingEventArgs.NativeFieldInfoPtr__propertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyChangingEventArgs.NativeFieldInfoPtr__propertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002126 RID: 8486
		private static readonly IntPtr NativeFieldInfoPtr__propertyName;

		// Token: 0x04002127 RID: 8487
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
