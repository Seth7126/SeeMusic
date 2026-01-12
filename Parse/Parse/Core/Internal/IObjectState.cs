using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse.Core.Internal
{
	// Token: 0x02000131 RID: 305
	public class IObjectState : Il2CppObjectBase
	{
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0003A674 File Offset: 0x00038874
		public unsafe virtual bool IsNew
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_get_IsNew_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x0003A6D0 File Offset: 0x000388D0
		public unsafe virtual string ClassName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_get_ClassName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x0003A728 File Offset: 0x00038928
		public unsafe virtual string ObjectId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_get_ObjectId_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0003A780 File Offset: 0x00038980
		public unsafe virtual Nullable<DateTime> UpdatedAt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_get_UpdatedAt_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0003A7D8 File Offset: 0x000389D8
		public unsafe virtual Nullable<DateTime> CreatedAt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_get_CreatedAt_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x170002FA RID: 762
		public unsafe virtual Object this[string key]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0003A8A8 File Offset: 0x00038AA8
		[CallerCount(0)]
		public unsafe virtual bool ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_ContainsKey_Public_Abstract_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0003A91C File Offset: 0x00038B1C
		[CallerCount(0)]
		public unsafe virtual IObjectState MutatedClone(Action<MutableObjectState> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectState.NativeMethodInfoPtr_MutatedClone_Public_Abstract_Virtual_New_IObjectState_Action_1_MutableObjectState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0003A994 File Offset: 0x00038B94
		// Note: this type is marked as 'beforefieldinit'.
		static IObjectState()
		{
			Il2CppClassPointerStore<IObjectState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IObjectState");
			IObjectState.NativeMethodInfoPtr_get_IsNew_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664628);
			IObjectState.NativeMethodInfoPtr_get_ClassName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664629);
			IObjectState.NativeMethodInfoPtr_get_ObjectId_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664630);
			IObjectState.NativeMethodInfoPtr_get_UpdatedAt_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664631);
			IObjectState.NativeMethodInfoPtr_get_CreatedAt_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664632);
			IObjectState.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664633);
			IObjectState.NativeMethodInfoPtr_ContainsKey_Public_Abstract_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664634);
			IObjectState.NativeMethodInfoPtr_MutatedClone_Public_Abstract_Virtual_New_IObjectState_Action_1_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectState>.NativeClassPtr, 100664635);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000072A0 File Offset: 0x000054A0
		public IObjectState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000788 RID: 1928
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNew_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000789 RID: 1929
		private static readonly IntPtr NativeMethodInfoPtr_get_ClassName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400078A RID: 1930
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectId_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400078B RID: 1931
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdatedAt_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0;

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeMethodInfoPtr_get_CreatedAt_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0;

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_Object_String_0;

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Abstract_Virtual_New_Boolean_String_0;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr_MutatedClone_Public_Abstract_Virtual_New_IObjectState_Action_1_MutableObjectState_0;
	}
}
