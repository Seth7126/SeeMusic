using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse.Core.Internal
{
	// Token: 0x02000138 RID: 312
	public class IParseFieldOperation : Il2CppObjectBase
	{
		// Token: 0x06000BA4 RID: 2980 RVA: 0x0003CE8C File Offset: 0x0003B08C
		[CallerCount(0)]
		public unsafe virtual Object Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseFieldOperation.NativeMethodInfoPtr_Encode_Public_Abstract_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0003CEF0 File Offset: 0x0003B0F0
		[CallerCount(0)]
		public unsafe virtual IParseFieldOperation MergeWithPrevious(IParseFieldOperation previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseFieldOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Abstract_Virtual_New_IParseFieldOperation_IParseFieldOperation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0003CF68 File Offset: 0x0003B168
		[CallerCount(0)]
		public unsafe virtual Object Apply(Object oldValue, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseFieldOperation.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Object_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0003CFF8 File Offset: 0x0003B1F8
		// Note: this type is marked as 'beforefieldinit'.
		static IParseFieldOperation()
		{
			Il2CppClassPointerStore<IParseFieldOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseFieldOperation");
			IParseFieldOperation.NativeMethodInfoPtr_Encode_Public_Abstract_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseFieldOperation>.NativeClassPtr, 100664696);
			IParseFieldOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Abstract_Virtual_New_IParseFieldOperation_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseFieldOperation>.NativeClassPtr, 100664697);
			IParseFieldOperation.NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseFieldOperation>.NativeClassPtr, 100664698);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseFieldOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Abstract_Virtual_New_Object_0;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr_MergeWithPrevious_Public_Abstract_Virtual_New_IParseFieldOperation_IParseFieldOperation_0;

		// Token: 0x040007E2 RID: 2018
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Abstract_Virtual_New_Object_Object_String_0;
	}
}
