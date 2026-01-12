using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002DB RID: 731
	public class PropertyChangedEventArgs : EventArgs
	{
		// Token: 0x06002A18 RID: 10776 RVA: 0x000D2D04 File Offset: 0x000D0F04
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 610478, RefRangeEnd = 610493, XrefRangeStart = 610473, XrefRangeEnd = 610478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyChangedEventArgs(string propertyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyChangedEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x000D2D68 File Offset: 0x000D0F68
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyChangedEventArgs()
		{
			Il2CppClassPointerStore<PropertyChangedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "PropertyChangedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyChangedEventArgs>.NativeClassPtr);
			PropertyChangedEventArgs.NativeFieldInfoPtr__propertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyChangedEventArgs>.NativeClassPtr, "_propertyName");
			PropertyChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyChangedEventArgs>.NativeClassPtr, 100668352);
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x00031148 File Offset: 0x0002F348
		public PropertyChangedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x000D2DC0 File Offset: 0x000D0FC0
		// (set) Token: 0x06002A1C RID: 10780 RVA: 0x000D2DE9 File Offset: 0x000D0FE9
		public unsafe string _propertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyChangedEventArgs.NativeFieldInfoPtr__propertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyChangedEventArgs.NativeFieldInfoPtr__propertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002122 RID: 8482
		private static readonly IntPtr NativeFieldInfoPtr__propertyName;

		// Token: 0x04002123 RID: 8483
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
