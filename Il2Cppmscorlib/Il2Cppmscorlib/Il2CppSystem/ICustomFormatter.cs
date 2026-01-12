using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem
{
	// Token: 0x02000100 RID: 256
	public class ICustomFormatter : Il2CppObjectBase
	{
		// Token: 0x06000D72 RID: 3442 RVA: 0x00050C08 File Offset: 0x0004EE08
		[CallerCount(0)]
		public unsafe virtual string Format(string format, Object arg, IFormatProvider formatProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomFormatter.NativeMethodInfoPtr_Format_Public_Abstract_Virtual_New_String_String_Object_IFormatProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x00050CA5 File Offset: 0x0004EEA5
		// Note: this type is marked as 'beforefieldinit'.
		static ICustomFormatter()
		{
			Il2CppClassPointerStore<ICustomFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ICustomFormatter");
			ICustomFormatter.NativeMethodInfoPtr_Format_Public_Abstract_Virtual_New_String_String_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomFormatter>.NativeClassPtr, 100665320);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x000068BA File Offset: 0x00004ABA
		public ICustomFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Abstract_Virtual_New_String_String_Object_IFormatProvider_0;
	}
}
