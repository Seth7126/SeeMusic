using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000552 RID: 1362
	public class _MemberInfo : Il2CppObjectBase
	{
		// Token: 0x06004297 RID: 17047 RVA: 0x00168E60 File Offset: 0x00167060
		[CallerCount(0)]
		public unsafe virtual Type GetIl2CppType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), _MemberInfo.NativeMethodInfoPtr_GetIl2CppType_Public_Abstract_Virtual_New_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x00168EC4 File Offset: 0x001670C4
		[CallerCount(0)]
		public unsafe virtual void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &riid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rgszNames;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cNames;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lcid;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rgDispId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), _MemberInfo.NativeMethodInfoPtr_GetIDsOfNames_Public_Abstract_Virtual_New_Void_byref_Guid_IntPtr_UInt32_UInt32_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x00168F70 File Offset: 0x00167170
		[CallerCount(0)]
		public unsafe virtual void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iTInfo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lcid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppTInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), _MemberInfo.NativeMethodInfoPtr_GetTypeInfo_Public_Abstract_Virtual_New_Void_UInt32_UInt32_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x00168FF8 File Offset: 0x001671F8
		[CallerCount(0)]
		public unsafe virtual void GetTypeInfoCount(out uint pcTInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pcTInfo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), _MemberInfo.NativeMethodInfoPtr_GetTypeInfoCount_Public_Abstract_Virtual_New_Void_byref_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x00169058 File Offset: 0x00167258
		[CallerCount(0)]
		public unsafe virtual void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dispIdMember;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &riid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lcid;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pDispParams;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pVarResult;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pExcepInfo;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref puArgErr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), _MemberInfo.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_UInt32_byref_Guid_UInt32_Int16_IntPtr_IntPtr_IntPtr_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x00169140 File Offset: 0x00167340
		// Note: this type is marked as 'beforefieldinit'.
		static _MemberInfo()
		{
			Il2CppClassPointerStore<_MemberInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "_MemberInfo");
			_MemberInfo.NativeMethodInfoPtr_GetIl2CppType_Public_Abstract_Virtual_New_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_MemberInfo>.NativeClassPtr, 100672174);
			_MemberInfo.NativeMethodInfoPtr_GetIDsOfNames_Public_Abstract_Virtual_New_Void_byref_Guid_IntPtr_UInt32_UInt32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_MemberInfo>.NativeClassPtr, 100672175);
			_MemberInfo.NativeMethodInfoPtr_GetTypeInfo_Public_Abstract_Virtual_New_Void_UInt32_UInt32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_MemberInfo>.NativeClassPtr, 100672176);
			_MemberInfo.NativeMethodInfoPtr_GetTypeInfoCount_Public_Abstract_Virtual_New_Void_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_MemberInfo>.NativeClassPtr, 100672177);
			_MemberInfo.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_UInt32_byref_Guid_UInt32_Int16_IntPtr_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_MemberInfo>.NativeClassPtr, 100672178);
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x000068BA File Offset: 0x00004ABA
		public _MemberInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040037F0 RID: 14320
		private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_Abstract_Virtual_New_Type_0;

		// Token: 0x040037F1 RID: 14321
		private static readonly IntPtr NativeMethodInfoPtr_GetIDsOfNames_Public_Abstract_Virtual_New_Void_byref_Guid_IntPtr_UInt32_UInt32_IntPtr_0;

		// Token: 0x040037F2 RID: 14322
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeInfo_Public_Abstract_Virtual_New_Void_UInt32_UInt32_IntPtr_0;

		// Token: 0x040037F3 RID: 14323
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeInfoCount_Public_Abstract_Virtual_New_Void_byref_UInt32_0;

		// Token: 0x040037F4 RID: 14324
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_UInt32_byref_Guid_UInt32_Int16_IntPtr_IntPtr_IntPtr_IntPtr_0;
	}
}
