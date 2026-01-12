using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Linq;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x0200003A RID: 58
	public class ParseObject : Object
	{
		// Token: 0x060001FE RID: 510 RVA: 0x0000C868 File Offset: 0x0000AA68
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1011444, RefRangeEnd = 1011453, XrefRangeStart = 1011435, XrefRangeEnd = 1011444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MutateState(Action<MutableObjectState> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_MutateState_Internal_Void_Action_1_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		public unsafe IObjectState State
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_State_Internal_get_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000C91C File Offset: 0x0000AB1C
		public unsafe static IParseObjectController ObjectController
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1011461, RefRangeEnd = 1011466, XrefRangeStart = 1011453, XrefRangeEnd = 1011461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_ObjectController_Internal_Static_get_IParseObjectController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseObjectController>(intPtr3) : null;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000C964 File Offset: 0x0000AB64
		public unsafe static IObjectSubclassingController SubclassingController
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1011474, RefRangeEnd = 1011488, XrefRangeStart = 1011466, XrefRangeEnd = 1011474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectSubclassingController>(intPtr3) : null;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000C9AC File Offset: 0x0000ABAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011488, XrefRangeEnd = 1011493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1011572, RefRangeEnd = 1011578, XrefRangeStart = 1011493, XrefRangeEnd = 1011572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseObject(string className)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000CA5C File Offset: 0x0000AC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011578, XrefRangeEnd = 1011586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseObject Create(string className)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Create_Public_Static_ParseObject_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000CABC File Offset: 0x0000ACBC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1011614, RefRangeEnd = 1011619, XrefRangeStart = 1011586, XrefRangeEnd = 1011614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseObject CreateWithoutData(string className, string objectId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(objectId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CreateWithoutData_Public_Static_ParseObject_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000CB34 File Offset: 0x0000AD34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1011635, RefRangeEnd = 1011636, XrefRangeStart = 1011619, XrefRangeEnd = 1011635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Create<T>() where T : ParseObject
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_Create_Public_Static_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000CB74 File Offset: 0x0000AD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011636, XrefRangeEnd = 1011649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CreateWithoutData<T>(string objectId) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_CreateWithoutData_Public_Static_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1011660, RefRangeEnd = 1011667, XrefRangeStart = 1011649, XrefRangeEnd = 1011660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T FromState<T>(IObjectState state, string defaultClassName) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_FromState_Internal_Static_T_IObjectState_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000CC3C File Offset: 0x0000AE3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1011677, RefRangeEnd = 1011680, XrefRangeStart = 1011667, XrefRangeEnd = 1011677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFieldForPropertyName(string className, string propertyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_GetFieldForPropertyName_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1011685, RefRangeEnd = 1011701, XrefRangeStart = 1011680, XrefRangeEnd = 1011685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProperty<T>(T value, string propertyName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_SetProperty_Protected_Void_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000CD58 File Offset: 0x0000AF58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1011706, RefRangeEnd = 1011708, XrefRangeStart = 1011701, XrefRangeEnd = 1011706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelation<T> GetRelationProperty<T>(string propertyName = null) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_GetRelationProperty_Protected_ParseRelation_1_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRelation<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000CDC8 File Offset: 0x0000AFC8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1011708, RefRangeEnd = 1011722, XrefRangeStart = 1011708, XrefRangeEnd = 1011708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetProperty<T>(string propertyName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_GetProperty_Protected_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000CE2C File Offset: 0x0000B02C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1011727, RefRangeEnd = 1011735, XrefRangeStart = 1011722, XrefRangeEnd = 1011727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetProperty<T>(T defaultValue, string propertyName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = defaultValue;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref defaultValue;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_GetProperty_Protected_T_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetDefaultValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_SetDefaultValues_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000CF38 File Offset: 0x0000B138
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1011747, RefRangeEnd = 1011751, XrefRangeStart = 1011735, XrefRangeEnd = 1011747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterSubclass<T>() where T : ParseObject, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_RegisterSubclass_Public_Static_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000CF6C File Offset: 0x0000B16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011751, XrefRangeEnd = 1011764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterSubclass(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_RegisterSubclass_Public_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000CFB8 File Offset: 0x0000B1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011764, XrefRangeEnd = 1011776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterSubclass<T>() where T : ParseObject, new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_UnregisterSubclass_Internal_Static_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011776, XrefRangeEnd = 1011789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterSubclass(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_UnregisterSubclass_Internal_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000D038 File Offset: 0x0000B238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011789, XrefRangeEnd = 1011804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Revert()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Revert_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000D07C File Offset: 0x0000B27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011804, XrefRangeEnd = 1011808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleFetchResult(IObjectState serverState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serverState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_HandleFetchResult_Internal_Virtual_New_Void_IObjectState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1011860, RefRangeEnd = 1011861, XrefRangeStart = 1011808, XrefRangeEnd = 1011860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleFailedSave(IDictionary<string, IParseFieldOperation> operationsBeforeSave)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operationsBeforeSave);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_HandleFailedSave_Internal_Void_IDictionary_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000D13C File Offset: 0x0000B33C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1011882, RefRangeEnd = 1011883, XrefRangeStart = 1011861, XrefRangeEnd = 1011882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleSave(IObjectState serverState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serverState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_HandleSave_Internal_Virtual_New_Void_IObjectState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011883, XrefRangeEnd = 1011992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MergeFromServer(IObjectState serverState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serverState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_MergeFromServer_Internal_Virtual_New_Void_IObjectState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000D204 File Offset: 0x0000B404
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1012057, RefRangeEnd = 1012058, XrefRangeStart = 1011992, XrefRangeEnd = 1012057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeFromObject(ParseObject other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_MergeFromObject_Internal_Void_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000D260 File Offset: 0x0000B460
		public unsafe bool HasDirtyChildren
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1012090, RefRangeEnd = 1012091, XrefRangeStart = 1012058, XrefRangeEnd = 1012090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_HasDirtyChildren_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1012115, RefRangeEnd = 1012122, XrefRangeStart = 1012091, XrefRangeEnd = 1012115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Object> DeepTraversal(Object root, bool traverseParseObjects = false, bool yieldRoot = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref traverseParseObjects;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yieldRoot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_DeepTraversal_Internal_Static_IEnumerable_1_Object_Object_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr3) : null;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000D334 File Offset: 0x0000B534
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1012129, RefRangeEnd = 1012131, XrefRangeStart = 1012122, XrefRangeEnd = 1012129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Object> DeepTraversalInternal(Object root, bool traverseParseObjects, ICollection<Object> seen)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref traverseParseObjects;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(seen);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_DeepTraversalInternal_Private_Static_IEnumerable_1_Object_Object_Boolean_ICollection_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr3) : null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012131, XrefRangeEnd = 1012157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<ParseObject> FindUnsavedChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_FindUnsavedChildren_Private_IEnumerable_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ParseObject>>(intPtr3) : null;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D418 File Offset: 0x0000B618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1012231, RefRangeEnd = 1012232, XrefRangeStart = 1012157, XrefRangeEnd = 1012231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, ParseObject> CollectFetchedObjects()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CollectFetchedObjects_Private_IDictionary_2_String_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, ParseObject>>(intPtr3) : null;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000D470 File Offset: 0x0000B670
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1012268, RefRangeEnd = 1012271, XrefRangeStart = 1012232, XrefRangeEnd = 1012268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDictionary<string, Object> ToJSONObjectForSaving(IDictionary<string, IParseFieldOperation> operations)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operations);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_ToJSONObjectForSaving_Internal_Static_IDictionary_2_String_Object_IDictionary_2_String_IParseFieldOperation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1012315, RefRangeEnd = 1012316, XrefRangeStart = 1012271, XrefRangeEnd = 1012315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> ServerDataToJSONObjectForSerialization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_ServerDataToJSONObjectForSerialization_Internal_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000D528 File Offset: 0x0000B728
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1012333, RefRangeEnd = 1012336, XrefRangeStart = 1012316, XrefRangeEnd = 1012333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, IParseFieldOperation> StartSave()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_StartSave_Internal_IDictionary_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseFieldOperation>>(intPtr3) : null;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000D580 File Offset: 0x0000B780
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1012395, RefRangeEnd = 1012398, XrefRangeStart = 1012336, XrefRangeEnd = 1012395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SaveAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_SaveAsync_Protected_Virtual_New_Task_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000D618 File Offset: 0x0000B818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012398, XrefRangeEnd = 1012403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SaveAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_SaveAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D670 File Offset: 0x0000B870
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1012419, RefRangeEnd = 1012423, XrefRangeStart = 1012403, XrefRangeEnd = 1012419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SaveAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_SaveAsync_Public_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012423, XrefRangeEnd = 1012451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<ParseObject> FetchAsyncInternal(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_FetchAsyncInternal_Internal_Virtual_New_Task_1_ParseObject_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000D77C File Offset: 0x0000B97C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1012552, RefRangeEnd = 1012554, XrefRangeStart = 1012451, XrefRangeEnd = 1012552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task DeepSaveAsync(Object obj, string sessionToken, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_DeepSaveAsync_Private_Static_Task_Object_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D810 File Offset: 0x0000BA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012554, XrefRangeEnd = 1012561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SaveAllAsync<T>(IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000D870 File Offset: 0x0000BA70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012561, XrefRangeEnd = 1012569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SaveAllAsync<T>(IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000D8EC File Offset: 0x0000BAEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1012585, RefRangeEnd = 1012587, XrefRangeStart = 1012569, XrefRangeEnd = 1012585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseObject> FetchAsyncInternal(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_FetchAsyncInternal_Internal_Task_1_ParseObject_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000D960 File Offset: 0x0000BB60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012587, XrefRangeEnd = 1012594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseObject> FetchIfNeededAsyncInternal(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_FetchIfNeededAsyncInternal_Internal_Task_1_ParseObject_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000D9EC File Offset: 0x0000BBEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1012610, RefRangeEnd = 1012612, XrefRangeStart = 1012594, XrefRangeEnd = 1012610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseObject> FetchIfNeededAsyncInternal(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_FetchIfNeededAsyncInternal_Internal_Task_1_ParseObject_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000DA60 File Offset: 0x0000BC60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012612, XrefRangeEnd = 1012619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllIfNeededAsync<T>(IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000DAC0 File Offset: 0x0000BCC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012619, XrefRangeEnd = 1012632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllIfNeededAsync<T>(IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000DB3C File Offset: 0x0000BD3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012632, XrefRangeEnd = 1012639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllAsync<T>(IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000DB9C File Offset: 0x0000BD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012639, XrefRangeEnd = 1012652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllAsync<T>(IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000DC18 File Offset: 0x0000BE18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012652, XrefRangeEnd = 1012659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllInternalAsync<T>(IEnumerable<T> objects, bool force, Task toAwait, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref force;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_FetchAllInternalAsync_Private_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_Boolean_Task_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1012694, RefRangeEnd = 1012695, XrefRangeStart = 1012659, XrefRangeEnd = 1012694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task DeleteAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_DeleteAsync_Internal_Task_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012695, XrefRangeEnd = 1012715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task DeleteAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_DeleteAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012715, XrefRangeEnd = 1012731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task DeleteAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_DeleteAsync_Public_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000DE18 File Offset: 0x0000C018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012731, XrefRangeEnd = 1012738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task DeleteAllAsync<T>(IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000DE78 File Offset: 0x0000C078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012738, XrefRangeEnd = 1012771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task DeleteAllAsync<T>(IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1012840, RefRangeEnd = 1012843, XrefRangeStart = 1012771, XrefRangeEnd = 1012840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CollectDirtyChildren(Object node, IList<ParseObject> dirtyChildren, ICollection<ParseObject> seen, ICollection<ParseObject> seenNew)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dirtyChildren);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(seen);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(seenNew);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CollectDirtyChildren_Private_Static_Void_Object_IList_1_ParseObject_ICollection_1_ParseObject_ICollection_1_ParseObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000DF88 File Offset: 0x0000C188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012843, XrefRangeEnd = 1012867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CollectDirtyChildren(Object node, IList<ParseObject> dirtyChildren)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dirtyChildren);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CollectDirtyChildren_Private_Static_Void_Object_IList_1_ParseObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000DFEC File Offset: 0x0000C1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1012867, XrefRangeEnd = 1012893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanBeSerializedAsValue(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CanBeSerializedAsValue_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000E044 File Offset: 0x0000C244
		public unsafe bool CanBeSerialized
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1012925, RefRangeEnd = 1012927, XrefRangeStart = 1012893, XrefRangeEnd = 1012925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_CanBeSerialized_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000E094 File Offset: 0x0000C294
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1013003, RefRangeEnd = 1013005, XrefRangeStart = 1012927, XrefRangeEnd = 1013003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> EnqueueForAll<T>(IEnumerable<ParseObject> objects, Func<Task, Task<T>> taskStart, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskStart);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_EnqueueForAll_Private_Static_Task_1_T_IEnumerable_1_ParseObject_Func_2_Task_Task_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000E128 File Offset: 0x0000C328
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013018, RefRangeEnd = 1013019, XrefRangeStart = 1013005, XrefRangeEnd = 1013018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Remove(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000E18C File Offset: 0x0000C38C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013057, RefRangeEnd = 1013058, XrefRangeStart = 1013019, XrefRangeEnd = 1013057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyOperations(IDictionary<string, IParseFieldOperation> operations, IDictionary<string, Object> map)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operations);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(map);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_ApplyOperations_Private_Void_IDictionary_2_String_IParseFieldOperation_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000E200 File Offset: 0x0000C400
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1013101, RefRangeEnd = 1013104, XrefRangeStart = 1013058, XrefRangeEnd = 1013101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RebuildEstimatedData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_RebuildEstimatedData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000E244 File Offset: 0x0000C444
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1013148, RefRangeEnd = 1013158, XrefRangeStart = 1013104, XrefRangeEnd = 1013148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformOperation(string key, IParseFieldOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_PerformOperation_Internal_Void_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		[CallerCount(0)]
		public unsafe virtual void OnSettingValue(ref string key, ref Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(key);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_OnSettingValue_Internal_Virtual_New_Void_byref_String_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			key = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr5 = intPtr2;
			value = ((intPtr5 == 0) ? null : new Object(intPtr5));
		}

		// Token: 0x170000AC RID: 172
		public unsafe virtual Object this[string key]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013158, XrefRangeEnd = 1013170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013170, XrefRangeEnd = 1013176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000E460 File Offset: 0x0000C660
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1013186, RefRangeEnd = 1013188, XrefRangeStart = 1013176, XrefRangeEnd = 1013186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Set_Internal_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000E4D4 File Offset: 0x0000C6D4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1013198, RefRangeEnd = 1013206, XrefRangeStart = 1013188, XrefRangeEnd = 1013198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIfDifferent<T>(string key, T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_SetIfDifferent_Internal_Void_String_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000E584 File Offset: 0x0000C784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013206, XrefRangeEnd = 1013207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Increment(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Increment_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013220, RefRangeEnd = 1013221, XrefRangeStart = 1013207, XrefRangeEnd = 1013220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Increment(string key, long amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Increment_Public_Void_String_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000E64C File Offset: 0x0000C84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013221, XrefRangeEnd = 1013234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Increment(string key, double amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Increment_Public_Void_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013234, XrefRangeEnd = 1013246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToList(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_AddToList_Public_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000E72C File Offset: 0x0000C92C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013259, RefRangeEnd = 1013260, XrefRangeStart = 1013246, XrefRangeEnd = 1013259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRangeToList<T>(string key, IEnumerable<T> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_AddRangeToList_Public_Void_String_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013260, XrefRangeEnd = 1013272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUniqueToList(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_AddUniqueToList_Public_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000E814 File Offset: 0x0000CA14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1013285, RefRangeEnd = 1013287, XrefRangeStart = 1013272, XrefRangeEnd = 1013285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRangeUniqueToList<T>(string key, IEnumerable<T> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_AddRangeUniqueToList_Public_Void_String_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000E888 File Offset: 0x0000CA88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013300, RefRangeEnd = 1013301, XrefRangeStart = 1013287, XrefRangeEnd = 1013300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAllFromList<T>(string key, IEnumerable<T> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_RemoveAllFromList_Public_Void_String_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000E8FC File Offset: 0x0000CAFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1013308, RefRangeEnd = 1013312, XrefRangeStart = 1013301, XrefRangeEnd = 1013308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_ContainsKey_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000E964 File Offset: 0x0000CB64
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1013324, RefRangeEnd = 1013331, XrefRangeStart = 1013312, XrefRangeEnd = 1013324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Get<T>(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_Get_Public_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013331, XrefRangeEnd = 1013333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelation<T> GetRelation<T>(string key) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_GetRelation_Public_ParseRelation_1_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRelation<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000EA38 File Offset: 0x0000CC38
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1013346, RefRangeEnd = 1013354, XrefRangeStart = 1013333, XrefRangeEnd = 1013346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue<T>(string key, out T result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref result;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ParseObject.MethodInfoStoreGeneric_TryGetValue_Public_Boolean_String_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000EB04 File Offset: 0x0000CD04
		public unsafe bool IsDataAvailable
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1013358, RefRangeEnd = 1013361, XrefRangeStart = 1013354, XrefRangeEnd = 1013358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_IsDataAvailable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000EB54 File Offset: 0x0000CD54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013370, RefRangeEnd = 1013371, XrefRangeStart = 1013361, XrefRangeEnd = 1013370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckIsDataAvailable(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CheckIsDataAvailable_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000EBBC File Offset: 0x0000CDBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1013376, RefRangeEnd = 1013377, XrefRangeStart = 1013371, XrefRangeEnd = 1013376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckGetAccess(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CheckGetAccess_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000EC18 File Offset: 0x0000CE18
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1013377, RefRangeEnd = 1013384, XrefRangeStart = 1013377, XrefRangeEnd = 1013377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckKeyIsMutable(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CheckKeyIsMutable_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000EC74 File Offset: 0x0000CE74
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsKeyMutable(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseObject.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013384, XrefRangeEnd = 1013403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSameId(ParseObject other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_HasSameId_Public_Boolean_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000ED50 File Offset: 0x0000CF50
		public unsafe IDictionary<string, IParseFieldOperation> CurrentOperations
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1013411, RefRangeEnd = 1013420, XrefRangeStart = 1013403, XrefRangeEnd = 1013411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_CurrentOperations_Internal_get_IDictionary_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseFieldOperation>>(intPtr3) : null;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000EDA8 File Offset: 0x0000CFA8
		public unsafe ICollection<string> Keys
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1013427, RefRangeEnd = 1013437, XrefRangeStart = 1013420, XrefRangeEnd = 1013427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_Keys_Public_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000EE00 File Offset: 0x0000D000
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000EE58 File Offset: 0x0000D058
		public unsafe ParseACL prop_ParseACL_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013437, XrefRangeEnd = 1013442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_ACL_Public_get_ParseACL_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseACL>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013442, XrefRangeEnd = 1013447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_set_ACL_Public_set_Void_ParseACL_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000EF04 File Offset: 0x0000D104
		public unsafe bool IsNew
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013447, XrefRangeEnd = 1013451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_IsNew_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013451, XrefRangeEnd = 1013466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_set_IsNew_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000EF58 File Offset: 0x0000D158
		public unsafe Nullable<DateTime> UpdatedAt
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1013469, RefRangeEnd = 1013471, XrefRangeStart = 1013466, XrefRangeEnd = 1013469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_UpdatedAt_Public_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000EFA4 File Offset: 0x0000D1A4
		public unsafe Nullable<DateTime> CreatedAt
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1013474, RefRangeEnd = 1013476, XrefRangeStart = 1013471, XrefRangeEnd = 1013474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_CreatedAt_Public_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000EFF0 File Offset: 0x0000D1F0
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000F040 File Offset: 0x0000D240
		public unsafe bool IsDirty
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1013481, RefRangeEnd = 1013484, XrefRangeStart = 1013476, XrefRangeEnd = 1013481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1013491, RefRangeEnd = 1013498, XrefRangeStart = 1013484, XrefRangeEnd = 1013491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_set_IsDirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000F094 File Offset: 0x0000D294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013498, XrefRangeEnd = 1013506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsKeyDirty(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_IsKeyDirty_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000F0FC File Offset: 0x0000D2FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1013517, RefRangeEnd = 1013519, XrefRangeStart = 1013506, XrefRangeEnd = 1013517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckIsDirty(bool considerChildren)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref considerChildren;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_CheckIsDirty_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000F160 File Offset: 0x0000D360
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		public unsafe string ObjectId
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1013523, RefRangeEnd = 1013537, XrefRangeStart = 1013519, XrefRangeEnd = 1013523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_ObjectId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013537, XrefRangeEnd = 1013539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_set_ObjectId_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000F208 File Offset: 0x0000D408
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1013558, RefRangeEnd = 1013560, XrefRangeStart = 1013539, XrefRangeEnd = 1013558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetObjectIdInternal(string objectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_SetObjectIdInternal_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000F264 File Offset: 0x0000D464
		public unsafe string ClassName
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1013564, RefRangeEnd = 1013573, XrefRangeStart = 1013560, XrefRangeEnd = 1013564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_get_ClassName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013573, XrefRangeEnd = 1013578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_Add_Public_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000F324 File Offset: 0x0000D524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013578, XrefRangeEnd = 1013585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<KeyValuePair<string, Object>> System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000F37C File Offset: 0x0000D57C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013585, XrefRangeEnd = 1013592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000F3D4 File Offset: 0x0000D5D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1013609, RefRangeEnd = 1013612, XrefRangeStart = 1013592, XrefRangeEnd = 1013609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<ParseObject> GetQuery(string className)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_GetQuery_Public_Static_ParseQuery_1_ParseObject_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseObject>>(intPtr3) : null;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000F434 File Offset: 0x0000D634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1013699, RefRangeEnd = 1013701, XrefRangeStart = 1013612, XrefRangeEnd = 1013699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFieldsChanged(IEnumerable<string> fieldNames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldNames);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_OnFieldsChanged_Protected_Void_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000F490 File Offset: 0x0000D690
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1013709, RefRangeEnd = 1013722, XrefRangeStart = 1013701, XrefRangeEnd = 1013709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPropertyChanged(string propertyName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_OnPropertyChanged_Protected_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013722, XrefRangeEnd = 1013726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_PropertyChanged(PropertyChangedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_add_PropertyChanged_Public_Virtual_Final_New_add_Void_PropertyChangedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000F548 File Offset: 0x0000D748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1013726, XrefRangeEnd = 1013730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_PropertyChanged(PropertyChangedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.NativeMethodInfoPtr_remove_PropertyChanged_Public_Virtual_Final_New_rem_Void_PropertyChangedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseObject()
		{
			Il2CppClassPointerStore<ParseObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject>.NativeClassPtr);
			ParseObject.NativeFieldInfoPtr_AutoClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "AutoClassName");
			ParseObject.NativeFieldInfoPtr_isCompiledByIL2CPP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "isCompiledByIL2CPP");
			ParseObject.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "mutex");
			ParseObject.NativeFieldInfoPtr_operationSetQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "operationSetQueue");
			ParseObject.NativeFieldInfoPtr_estimatedData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "estimatedData");
			ParseObject.NativeFieldInfoPtr_isCreatingPointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "isCreatingPointer");
			ParseObject.NativeFieldInfoPtr_hasBeenFetched = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "hasBeenFetched");
			ParseObject.NativeFieldInfoPtr_dirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "dirty");
			ParseObject.NativeFieldInfoPtr_taskQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "taskQueue");
			ParseObject.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "state");
			ParseObject.NativeFieldInfoPtr_propertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "propertyChanged");
			ParseObject.NativeMethodInfoPtr_MutateState_Internal_Void_Action_1_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663558);
			ParseObject.NativeMethodInfoPtr_get_State_Internal_get_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663559);
			ParseObject.NativeMethodInfoPtr_get_ObjectController_Internal_Static_get_IParseObjectController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663560);
			ParseObject.NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663561);
			ParseObject.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663562);
			ParseObject.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663563);
			ParseObject.NativeMethodInfoPtr_Create_Public_Static_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663564);
			ParseObject.NativeMethodInfoPtr_CreateWithoutData_Public_Static_ParseObject_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663565);
			ParseObject.NativeMethodInfoPtr_Create_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663566);
			ParseObject.NativeMethodInfoPtr_CreateWithoutData_Public_Static_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663567);
			ParseObject.NativeMethodInfoPtr_FromState_Internal_Static_T_IObjectState_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663568);
			ParseObject.NativeMethodInfoPtr_GetFieldForPropertyName_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663569);
			ParseObject.NativeMethodInfoPtr_SetProperty_Protected_Void_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663570);
			ParseObject.NativeMethodInfoPtr_GetRelationProperty_Protected_ParseRelation_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663571);
			ParseObject.NativeMethodInfoPtr_GetProperty_Protected_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663572);
			ParseObject.NativeMethodInfoPtr_GetProperty_Protected_T_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663573);
			ParseObject.NativeMethodInfoPtr_SetDefaultValues_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663574);
			ParseObject.NativeMethodInfoPtr_RegisterSubclass_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663575);
			ParseObject.NativeMethodInfoPtr_RegisterSubclass_Public_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663576);
			ParseObject.NativeMethodInfoPtr_UnregisterSubclass_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663577);
			ParseObject.NativeMethodInfoPtr_UnregisterSubclass_Internal_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663578);
			ParseObject.NativeMethodInfoPtr_Revert_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663579);
			ParseObject.NativeMethodInfoPtr_HandleFetchResult_Internal_Virtual_New_Void_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663580);
			ParseObject.NativeMethodInfoPtr_HandleFailedSave_Internal_Void_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663581);
			ParseObject.NativeMethodInfoPtr_HandleSave_Internal_Virtual_New_Void_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663582);
			ParseObject.NativeMethodInfoPtr_MergeFromServer_Internal_Virtual_New_Void_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663583);
			ParseObject.NativeMethodInfoPtr_MergeFromObject_Internal_Void_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663584);
			ParseObject.NativeMethodInfoPtr_get_HasDirtyChildren_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663585);
			ParseObject.NativeMethodInfoPtr_DeepTraversal_Internal_Static_IEnumerable_1_Object_Object_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663586);
			ParseObject.NativeMethodInfoPtr_DeepTraversalInternal_Private_Static_IEnumerable_1_Object_Object_Boolean_ICollection_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663587);
			ParseObject.NativeMethodInfoPtr_FindUnsavedChildren_Private_IEnumerable_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663588);
			ParseObject.NativeMethodInfoPtr_CollectFetchedObjects_Private_IDictionary_2_String_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663589);
			ParseObject.NativeMethodInfoPtr_ToJSONObjectForSaving_Internal_Static_IDictionary_2_String_Object_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663590);
			ParseObject.NativeMethodInfoPtr_ServerDataToJSONObjectForSerialization_Internal_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663591);
			ParseObject.NativeMethodInfoPtr_StartSave_Internal_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663592);
			ParseObject.NativeMethodInfoPtr_SaveAsync_Protected_Virtual_New_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663593);
			ParseObject.NativeMethodInfoPtr_SaveAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663594);
			ParseObject.NativeMethodInfoPtr_SaveAsync_Public_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663595);
			ParseObject.NativeMethodInfoPtr_FetchAsyncInternal_Internal_Virtual_New_Task_1_ParseObject_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663596);
			ParseObject.NativeMethodInfoPtr_DeepSaveAsync_Private_Static_Task_Object_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663597);
			ParseObject.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663598);
			ParseObject.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663599);
			ParseObject.NativeMethodInfoPtr_FetchAsyncInternal_Internal_Task_1_ParseObject_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663600);
			ParseObject.NativeMethodInfoPtr_FetchIfNeededAsyncInternal_Internal_Task_1_ParseObject_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663601);
			ParseObject.NativeMethodInfoPtr_FetchIfNeededAsyncInternal_Internal_Task_1_ParseObject_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663602);
			ParseObject.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663603);
			ParseObject.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663604);
			ParseObject.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663605);
			ParseObject.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663606);
			ParseObject.NativeMethodInfoPtr_FetchAllInternalAsync_Private_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_Boolean_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663607);
			ParseObject.NativeMethodInfoPtr_DeleteAsync_Internal_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663608);
			ParseObject.NativeMethodInfoPtr_DeleteAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663609);
			ParseObject.NativeMethodInfoPtr_DeleteAsync_Public_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663610);
			ParseObject.NativeMethodInfoPtr_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663611);
			ParseObject.NativeMethodInfoPtr_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663612);
			ParseObject.NativeMethodInfoPtr_CollectDirtyChildren_Private_Static_Void_Object_IList_1_ParseObject_ICollection_1_ParseObject_ICollection_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663613);
			ParseObject.NativeMethodInfoPtr_CollectDirtyChildren_Private_Static_Void_Object_IList_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663614);
			ParseObject.NativeMethodInfoPtr_CanBeSerializedAsValue_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663615);
			ParseObject.NativeMethodInfoPtr_get_CanBeSerialized_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663616);
			ParseObject.NativeMethodInfoPtr_EnqueueForAll_Private_Static_Task_1_T_IEnumerable_1_ParseObject_Func_2_Task_Task_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663617);
			ParseObject.NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663618);
			ParseObject.NativeMethodInfoPtr_ApplyOperations_Private_Void_IDictionary_2_String_IParseFieldOperation_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663619);
			ParseObject.NativeMethodInfoPtr_RebuildEstimatedData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663620);
			ParseObject.NativeMethodInfoPtr_PerformOperation_Internal_Void_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663621);
			ParseObject.NativeMethodInfoPtr_OnSettingValue_Internal_Virtual_New_Void_byref_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663622);
			ParseObject.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663623);
			ParseObject.NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663624);
			ParseObject.NativeMethodInfoPtr_Set_Internal_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663625);
			ParseObject.NativeMethodInfoPtr_SetIfDifferent_Internal_Void_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663626);
			ParseObject.NativeMethodInfoPtr_Increment_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663627);
			ParseObject.NativeMethodInfoPtr_Increment_Public_Void_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663628);
			ParseObject.NativeMethodInfoPtr_Increment_Public_Void_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663629);
			ParseObject.NativeMethodInfoPtr_AddToList_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663630);
			ParseObject.NativeMethodInfoPtr_AddRangeToList_Public_Void_String_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663631);
			ParseObject.NativeMethodInfoPtr_AddUniqueToList_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663632);
			ParseObject.NativeMethodInfoPtr_AddRangeUniqueToList_Public_Void_String_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663633);
			ParseObject.NativeMethodInfoPtr_RemoveAllFromList_Public_Void_String_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663634);
			ParseObject.NativeMethodInfoPtr_ContainsKey_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663635);
			ParseObject.NativeMethodInfoPtr_Get_Public_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663636);
			ParseObject.NativeMethodInfoPtr_GetRelation_Public_ParseRelation_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663637);
			ParseObject.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663638);
			ParseObject.NativeMethodInfoPtr_get_IsDataAvailable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663639);
			ParseObject.NativeMethodInfoPtr_CheckIsDataAvailable_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663640);
			ParseObject.NativeMethodInfoPtr_CheckGetAccess_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663641);
			ParseObject.NativeMethodInfoPtr_CheckKeyIsMutable_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663642);
			ParseObject.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663643);
			ParseObject.NativeMethodInfoPtr_HasSameId_Public_Boolean_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663644);
			ParseObject.NativeMethodInfoPtr_get_CurrentOperations_Internal_get_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663645);
			ParseObject.NativeMethodInfoPtr_get_Keys_Public_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663646);
			ParseObject.NativeMethodInfoPtr_get_ACL_Public_get_ParseACL_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663647);
			ParseObject.NativeMethodInfoPtr_set_ACL_Public_set_Void_ParseACL_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663648);
			ParseObject.NativeMethodInfoPtr_get_IsNew_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663649);
			ParseObject.NativeMethodInfoPtr_set_IsNew_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663650);
			ParseObject.NativeMethodInfoPtr_get_UpdatedAt_Public_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663651);
			ParseObject.NativeMethodInfoPtr_get_CreatedAt_Public_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663652);
			ParseObject.NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663653);
			ParseObject.NativeMethodInfoPtr_set_IsDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663654);
			ParseObject.NativeMethodInfoPtr_IsKeyDirty_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663655);
			ParseObject.NativeMethodInfoPtr_CheckIsDirty_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663656);
			ParseObject.NativeMethodInfoPtr_get_ObjectId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663657);
			ParseObject.NativeMethodInfoPtr_set_ObjectId_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663658);
			ParseObject.NativeMethodInfoPtr_SetObjectIdInternal_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663659);
			ParseObject.NativeMethodInfoPtr_get_ClassName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663660);
			ParseObject.NativeMethodInfoPtr_Add_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663661);
			ParseObject.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663662);
			ParseObject.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663663);
			ParseObject.NativeMethodInfoPtr_GetQuery_Public_Static_ParseQuery_1_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663664);
			ParseObject.NativeMethodInfoPtr_OnFieldsChanged_Protected_Void_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663665);
			ParseObject.NativeMethodInfoPtr_OnPropertyChanged_Protected_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663666);
			ParseObject.NativeMethodInfoPtr_add_PropertyChanged_Public_Virtual_Final_New_add_Void_PropertyChangedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663667);
			ParseObject.NativeMethodInfoPtr_remove_PropertyChanged_Public_Virtual_Final_New_rem_Void_PropertyChangedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, 100663668);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002409 File Offset: 0x00000609
		public ParseObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000FF5C File Offset: 0x0000E15C
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0000FF7C File Offset: 0x0000E17C
		public unsafe static string AutoClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseObject.NativeFieldInfoPtr_AutoClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseObject.NativeFieldInfoPtr_AutoClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000FF94 File Offset: 0x0000E194
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000FFB2 File Offset: 0x0000E1B2
		public unsafe static bool isCompiledByIL2CPP
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ParseObject.NativeFieldInfoPtr_isCompiledByIL2CPP, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseObject.NativeFieldInfoPtr_isCompiledByIL2CPP, (void*)(&value));
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000FFF8 File Offset: 0x0000E1F8
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00010020 File Offset: 0x0000E220
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00010054 File Offset: 0x0000E254
		public unsafe LinkedList<IDictionary<string, IParseFieldOperation>> operationSetQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_operationSetQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<IDictionary<string, IParseFieldOperation>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_operationSetQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0001007C File Offset: 0x0000E27C
		// (set) Token: 0x06000278 RID: 632 RVA: 0x000100B0 File Offset: 0x0000E2B0
		public unsafe IDictionary<string, Object> estimatedData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_estimatedData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_estimatedData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000279 RID: 633 RVA: 0x000100D8 File Offset: 0x0000E2D8
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00010103 File Offset: 0x0000E303
		public unsafe static ThreadLocal<bool> isCreatingPointer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseObject.NativeFieldInfoPtr_isCreatingPointer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseObject.NativeFieldInfoPtr_isCreatingPointer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00010118 File Offset: 0x0000E318
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00010140 File Offset: 0x0000E340
		public unsafe bool hasBeenFetched
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_hasBeenFetched);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_hasBeenFetched)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00010164 File Offset: 0x0000E364
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0001018C File Offset: 0x0000E38C
		public unsafe bool dirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_dirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_dirty)) = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600027F RID: 639 RVA: 0x000101B0 File Offset: 0x0000E3B0
		// (set) Token: 0x06000280 RID: 640 RVA: 0x000101E4 File Offset: 0x0000E3E4
		public unsafe TaskQueue taskQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_taskQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_taskQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0001020C File Offset: 0x0000E40C
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00010240 File Offset: 0x0000E440
		public unsafe IObjectState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00010268 File Offset: 0x0000E468
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0001029C File Offset: 0x0000E49C
		public unsafe SynchronizedEventHandler<PropertyChangedEventArgs> propertyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_propertyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizedEventHandler<PropertyChangedEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.NativeFieldInfoPtr_propertyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeFieldInfoPtr_AutoClassName;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeFieldInfoPtr_isCompiledByIL2CPP;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_operationSetQueue;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_estimatedData;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr_isCreatingPointer;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_hasBeenFetched;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_dirty;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_taskQueue;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_propertyChanged;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_MutateState_Internal_Void_Action_1_MutableObjectState_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Internal_get_IObjectState_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectController_Internal_Static_get_IParseObjectController_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_get_SubclassingController_Internal_Static_get_IObjectSubclassingController_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ParseObject_String_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithoutData_Public_Static_ParseObject_String_String_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_T_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithoutData_Public_Static_T_String_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_FromState_Internal_Static_T_IObjectState_String_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldForPropertyName_Private_Static_String_String_String_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_SetProperty_Protected_Void_T_String_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_GetRelationProperty_Protected_ParseRelation_1_T_String_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Protected_T_String_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Protected_T_T_String_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultValues_Internal_Virtual_New_Void_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSubclass_Public_Static_Void_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSubclass_Public_Static_Void_Type_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSubclass_Internal_Static_Void_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSubclass_Internal_Static_Void_Type_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_Revert_Public_Void_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_HandleFetchResult_Internal_Virtual_New_Void_IObjectState_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_HandleFailedSave_Internal_Void_IDictionary_2_String_IParseFieldOperation_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_HandleSave_Internal_Virtual_New_Void_IObjectState_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_MergeFromServer_Internal_Virtual_New_Void_IObjectState_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_MergeFromObject_Internal_Void_ParseObject_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDirtyChildren_Private_get_Boolean_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_DeepTraversal_Internal_Static_IEnumerable_1_Object_Object_Boolean_Boolean_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_DeepTraversalInternal_Private_Static_IEnumerable_1_Object_Object_Boolean_ICollection_1_Object_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_FindUnsavedChildren_Private_IEnumerable_1_ParseObject_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_CollectFetchedObjects_Private_IDictionary_2_String_ParseObject_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_ToJSONObjectForSaving_Internal_Static_IDictionary_2_String_Object_IDictionary_2_String_IParseFieldOperation_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_ServerDataToJSONObjectForSerialization_Internal_IDictionary_2_String_Object_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_StartSave_Internal_IDictionary_2_String_IParseFieldOperation_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Protected_Virtual_New_Task_Task_CancellationToken_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Task_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Task_CancellationToken_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_FetchAsyncInternal_Internal_Virtual_New_Task_1_ParseObject_Task_CancellationToken_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_DeepSaveAsync_Private_Static_Task_Object_String_CancellationToken_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_FetchAsyncInternal_Internal_Task_1_ParseObject_CancellationToken_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_FetchIfNeededAsyncInternal_Internal_Task_1_ParseObject_Task_CancellationToken_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_FetchIfNeededAsyncInternal_Internal_Task_1_ParseObject_CancellationToken_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllInternalAsync_Private_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_Boolean_Task_CancellationToken_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAsync_Internal_Task_Task_CancellationToken_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAsync_Public_Task_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAsync_Public_Task_CancellationToken_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_CollectDirtyChildren_Private_Static_Void_Object_IList_1_ParseObject_ICollection_1_ParseObject_ICollection_1_ParseObject_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_CollectDirtyChildren_Private_Static_Void_Object_IList_1_ParseObject_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_CanBeSerializedAsValue_Private_Static_Boolean_Object_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_get_CanBeSerialized_Private_get_Boolean_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_EnqueueForAll_Private_Static_Task_1_T_IEnumerable_1_ParseObject_Func_2_Task_Task_1_T_CancellationToken_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_String_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_ApplyOperations_Private_Void_IDictionary_2_String_IParseFieldOperation_IDictionary_2_String_Object_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_RebuildEstimatedData_Internal_Void_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_PerformOperation_Internal_Void_String_IParseFieldOperation_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_OnSettingValue_Internal_Virtual_New_Void_byref_String_byref_Object_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Object_String_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_String_Object_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_String_Object_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_SetIfDifferent_Internal_Void_String_T_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Void_String_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Void_String_Int64_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Void_String_Double_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_AddToList_Public_Void_String_Object_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_AddRangeToList_Public_Void_String_IEnumerable_1_T_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_AddUniqueToList_Public_Void_String_Object_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_AddRangeUniqueToList_Public_Void_String_IEnumerable_1_T_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAllFromList_Public_Void_String_IEnumerable_1_T_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Boolean_String_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_T_String_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_GetRelation_Public_ParseRelation_1_T_String_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_T_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDataAvailable_Public_get_Boolean_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsDataAvailable_Private_Boolean_String_0;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeMethodInfoPtr_CheckGetAccess_Private_Void_String_0;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeMethodInfoPtr_CheckKeyIsMutable_Private_Void_String_0;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_New_Boolean_String_0;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeMethodInfoPtr_HasSameId_Public_Boolean_ParseObject_0;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOperations_Internal_get_IDictionary_2_String_IParseFieldOperation_0;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_get_ICollection_1_String_0;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeMethodInfoPtr_get_ACL_Public_get_ParseACL_0;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_set_ACL_Public_set_Void_ParseACL_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNew_Public_get_Boolean_0;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNew_Internal_set_Void_Boolean_0;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdatedAt_Public_get_Nullable_1_DateTime_0;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_get_CreatedAt_Public_get_Nullable_1_DateTime_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDirty_Internal_set_Void_Boolean_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyDirty_Public_Boolean_String_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsDirty_Private_Boolean_Boolean_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectId_Public_get_String_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectId_Public_set_Void_String_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_SetObjectIdInternal_Private_Void_String_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_get_ClassName_Public_get_String_0;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_Object_0;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Object___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_Object_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_GetQuery_Public_Static_ParseQuery_1_ParseObject_String_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr_OnFieldsChanged_Protected_Void_IEnumerable_1_String_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_OnPropertyChanged_Protected_Void_String_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_add_PropertyChanged_Public_Virtual_Final_New_add_Void_PropertyChangedEventHandler_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_remove_PropertyChanged_Public_Virtual_Final_New_rem_Void_PropertyChangedEventHandler_0;

		// Token: 0x0200003B RID: 59
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass37_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique : Object
		{
			// Token: 0x06000285 RID: 645 RVA: 0x000102C4 File Offset: 0x0000E4C4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000286 RID: 646 RVA: 0x00010310 File Offset: 0x0000E510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010619, XrefRangeEnd = 1010621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _HandleSave_b__0(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeMethodInfoPtr__HandleSave_b__0_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000287 RID: 647 RVA: 0x0001036C File Offset: 0x0000E56C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass37_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeFieldInfoPtr_operationsBeforeSave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique>.NativeClassPtr, "operationsBeforeSave");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique>.NativeClassPtr, 100663670);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeMethodInfoPtr__HandleSave_b__0_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique>.NativeClassPtr, 100663671);
			}

			// Token: 0x06000288 RID: 648 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000289 RID: 649 RVA: 0x000103D4 File Offset: 0x0000E5D4
			// (set) Token: 0x0600028A RID: 650 RVA: 0x00010408 File Offset: 0x0000E608
			public unsafe IDictionary<string, IParseFieldOperation> operationsBeforeSave
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeFieldInfoPtr_operationsBeforeSave);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseFieldOperation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedID2StIPopUnique.NativeFieldInfoPtr_operationsBeforeSave), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400020A RID: 522
			private static readonly IntPtr NativeFieldInfoPtr_operationsBeforeSave;

			// Token: 0x0400020B RID: 523
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400020C RID: 524
			private static readonly IntPtr NativeMethodInfoPtr__HandleSave_b__0_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x0200003C RID: 60
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique : Object
		{
			// Token: 0x0600028B RID: 651 RVA: 0x00010430 File Offset: 0x0000E630
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028C RID: 652 RVA: 0x0001047C File Offset: 0x0000E67C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010621, XrefRangeEnd = 1010623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MergeFromServer_b__2(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeMethodInfoPtr__MergeFromServer_b__2_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600028D RID: 653 RVA: 0x000104D8 File Offset: 0x0000E6D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010623, XrefRangeEnd = 1010625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MergeFromServer_b__3(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeMethodInfoPtr__MergeFromServer_b__3_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600028E RID: 654 RVA: 0x00010534 File Offset: 0x0000E734
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeFieldInfoPtr_newServerData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr, "newServerData");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeFieldInfoPtr_serverState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr, "serverState");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr, 100663672);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeMethodInfoPtr__MergeFromServer_b__2_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr, 100663673);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeMethodInfoPtr__MergeFromServer_b__3_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique>.NativeClassPtr, 100663674);
			}

			// Token: 0x0600028F RID: 655 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000290 RID: 656 RVA: 0x000105C4 File Offset: 0x0000E7C4
			// (set) Token: 0x06000291 RID: 657 RVA: 0x000105F8 File Offset: 0x0000E7F8
			public unsafe Dictionary<string, Object> newServerData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeFieldInfoPtr_newServerData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeFieldInfoPtr_newServerData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000292 RID: 658 RVA: 0x00010620 File Offset: 0x0000E820
			// (set) Token: 0x06000293 RID: 659 RVA: 0x00010654 File Offset: 0x0000E854
			public unsafe IObjectState serverState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeFieldInfoPtr_serverState);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedDi2StObneIOseUnique.NativeFieldInfoPtr_serverState), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400020D RID: 525
			private static readonly IntPtr NativeFieldInfoPtr_newServerData;

			// Token: 0x0400020E RID: 526
			private static readonly IntPtr NativeFieldInfoPtr_serverState;

			// Token: 0x0400020F RID: 527
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000210 RID: 528
			private static readonly IntPtr NativeMethodInfoPtr__MergeFromServer_b__2_Internal_Void_MutableObjectState_0;

			// Token: 0x04000211 RID: 529
			private static readonly IntPtr NativeMethodInfoPtr__MergeFromServer_b__3_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("Parse.ParseObject/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique : Object
		{
			// Token: 0x06000294 RID: 660 RVA: 0x0001067C File Offset: 0x0000E87C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000295 RID: 661 RVA: 0x000106C8 File Offset: 0x0000E8C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010625, XrefRangeEnd = 1010626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _MergeFromServer_b__38_0(KeyValuePair<string, Object> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromServer_b__38_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000296 RID: 662 RVA: 0x00010730 File Offset: 0x0000E930
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010626, XrefRangeEnd = 1010627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _MergeFromServer_b__38_1(KeyValuePair<string, Object> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromServer_b__38_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000297 RID: 663 RVA: 0x000107A4 File Offset: 0x0000E9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010627, XrefRangeEnd = 1010628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _MergeFromObject_b__39_0(KeyValuePair<string, IParseFieldOperation> entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(entry));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromObject_b__39_0_Internal_String_KeyValuePair_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000298 RID: 664 RVA: 0x0001080C File Offset: 0x0000EA0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010628, XrefRangeEnd = 1010629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IParseFieldOperation _MergeFromObject_b__39_1(KeyValuePair<string, IParseFieldOperation> entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(entry));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromObject_b__39_1_Internal_IParseFieldOperation_KeyValuePair_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
				}
			}

			// Token: 0x06000299 RID: 665 RVA: 0x00010880 File Offset: 0x0000EA80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010629, XrefRangeEnd = 1010631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FindUnsavedChildren_b__44_0(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__FindUnsavedChildren_b__44_0_Internal_Boolean_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600029A RID: 666 RVA: 0x000108E8 File Offset: 0x0000EAE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010631, XrefRangeEnd = 1010634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CollectFetchedObjects_b__45_0(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_0_Internal_Boolean_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600029B RID: 667 RVA: 0x00010950 File Offset: 0x0000EB50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010634, XrefRangeEnd = 1010638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CollectFetchedObjects_b__45_1(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_1_Internal_String_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600029C RID: 668 RVA: 0x000109B4 File Offset: 0x0000EBB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010638, XrefRangeEnd = 1010642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CollectFetchedObjects_b__45_2(IGrouping<string, ParseObject> group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_2_Internal_String_IGrouping_2_String_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600029D RID: 669 RVA: 0x00010A18 File Offset: 0x0000EC18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010642, XrefRangeEnd = 1010645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseObject _CollectFetchedObjects_b__45_3(IGrouping<string, ParseObject> group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_3_Internal_ParseObject_IGrouping_2_String_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
				}
			}

			// Token: 0x0600029E RID: 670 RVA: 0x00010A88 File Offset: 0x0000EC88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010645, XrefRangeEnd = 1010646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ServerDataToJSONObjectForSerialization_b__47_0(KeyValuePair<string, Object> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__ServerDataToJSONObjectForSerialization_b__47_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600029F RID: 671 RVA: 0x00010AF0 File Offset: 0x0000ECF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010646, XrefRangeEnd = 1010647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _ServerDataToJSONObjectForSerialization_b__47_1(KeyValuePair<string, Object> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__ServerDataToJSONObjectForSerialization_b__47_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002A0 RID: 672 RVA: 0x00010B64 File Offset: 0x0000ED64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010647, XrefRangeEnd = 1010652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DeepSaveAsync_b__53_0(ParseFile f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_0_Internal_Boolean_ParseFile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002A1 RID: 673 RVA: 0x00010BCC File Offset: 0x0000EDCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010652, XrefRangeEnd = 1010654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DeepSaveAsync_b__53_5(ParseObject item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_5_Internal_Boolean_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002A2 RID: 674 RVA: 0x00010C34 File Offset: 0x0000EE34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010654, XrefRangeEnd = 1010655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DeepSaveAsync_b__53_6(ParseObject item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_6_Internal_Boolean_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002A3 RID: 675 RVA: 0x00010C9C File Offset: 0x0000EE9C
			[CallerCount(0)]
			public unsafe IObjectState _DeepSaveAsync_b__53_10(ParseObject item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_10_Internal_IObjectState_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x00010D0C File Offset: 0x0000EF0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010655, XrefRangeEnd = 1010657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IDictionary<string, IParseFieldOperation> _DeepSaveAsync_b__53_11(ParseObject item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_11_Internal_IDictionary_2_String_IParseFieldOperation_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseFieldOperation>>(intPtr3) : null;
				}
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x00010D7C File Offset: 0x0000EF7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010657, XrefRangeEnd = 1010663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType3<ParseObject, IDictionary<string, IParseFieldOperation>> _DeepSaveAsync_b__53_13(ParseObject item, IDictionary<string, IParseFieldOperation> ops)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ops);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_13_Internal___f__AnonymousType3_2_ParseObject_IDictionary_2_String_IParseFieldOperation_ParseObject_IDictionary_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType3<ParseObject, IDictionary<string, IParseFieldOperation>>>(intPtr3) : null;
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x00010E04 File Offset: 0x0000F004
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010663, XrefRangeEnd = 1010669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType4<ParseObject, IObjectState> _DeepSaveAsync_b__53_14(ParseObject item, IObjectState state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_14_Internal___f__AnonymousType4_2_ParseObject_IObjectState_ParseObject_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType4<ParseObject, IObjectState>>(intPtr3) : null;
			}

			// Token: 0x060002A7 RID: 679 RVA: 0x00010E8C File Offset: 0x0000F08C
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _DeepSaveAsync_b__53_9(Task<Il2CppReferenceArray<IObjectState>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_9_Internal_Object_Task_1_Il2CppReferenceArray_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x00010EFC File Offset: 0x0000F0FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010669, XrefRangeEnd = 1010672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CanBeSerializedAsValue_b__71_0(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CanBeSerializedAsValue_b__71_0_Internal_Boolean_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x00010F64 File Offset: 0x0000F164
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010672, XrefRangeEnd = 1010673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _OnFieldsChanged_b__133_0(KeyValuePair<string, string> m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(m));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__OnFieldsChanged_b__133_0_Internal_String_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060002AA RID: 682 RVA: 0x00010FCC File Offset: 0x0000F1CC
			[CallerCount(0)]
			public unsafe string _OnFieldsChanged_b__133_1(string f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__OnFieldsChanged_b__133_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060002AB RID: 683 RVA: 0x00011030 File Offset: 0x0000F230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010673, XrefRangeEnd = 1010674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _OnFieldsChanged_b__133_2(KeyValuePair<string, string> m, string f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(m));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__OnFieldsChanged_b__133_2_Internal_String_KeyValuePair_2_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060002AC RID: 684 RVA: 0x000110B0 File Offset: 0x0000F2B0
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__139_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr___cctor_b__139_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002AD RID: 685 RVA: 0x00011100 File Offset: 0x0000F300
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__38_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__38_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__38_1");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__39_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__39_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__39_1");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__44_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__44_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__45_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__45_1");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__45_2");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__45_3");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__47_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__47_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__47_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__47_1");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_5");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_6");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_10");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_11");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_13");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_14");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__53_9");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__71_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__71_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__133_0");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__133_1");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, "<>9__133_2");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663676);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromServer_b__38_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663677);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromServer_b__38_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663678);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromObject_b__39_0_Internal_String_KeyValuePair_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663679);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__MergeFromObject_b__39_1_Internal_IParseFieldOperation_KeyValuePair_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663680);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__FindUnsavedChildren_b__44_0_Internal_Boolean_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663681);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_0_Internal_Boolean_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663682);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_1_Internal_String_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663683);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_2_Internal_String_IGrouping_2_String_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663684);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CollectFetchedObjects_b__45_3_Internal_ParseObject_IGrouping_2_String_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663685);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__ServerDataToJSONObjectForSerialization_b__47_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663686);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__ServerDataToJSONObjectForSerialization_b__47_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663687);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_0_Internal_Boolean_ParseFile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663688);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_5_Internal_Boolean_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663689);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_6_Internal_Boolean_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663690);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_10_Internal_IObjectState_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663691);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_11_Internal_IDictionary_2_String_IParseFieldOperation_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663692);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_13_Internal___f__AnonymousType3_2_ParseObject_IDictionary_2_String_IParseFieldOperation_ParseObject_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663693);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_14_Internal___f__AnonymousType4_2_ParseObject_IObjectState_ParseObject_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663694);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__DeepSaveAsync_b__53_9_Internal_Object_Task_1_Il2CppReferenceArray_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663695);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__CanBeSerializedAsValue_b__71_0_Internal_Boolean_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663696);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__OnFieldsChanged_b__133_0_Internal_String_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663697);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__OnFieldsChanged_b__133_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663698);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr__OnFieldsChanged_b__133_2_Internal_String_KeyValuePair_2_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663699);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeMethodInfoPtr___cctor_b__139_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>.NativeClassPtr, 100663700);
			}

			// Token: 0x060002AE RID: 686 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060002AF RID: 687 RVA: 0x00011500 File Offset: 0x0000F700
			// (set) Token: 0x060002B0 RID: 688 RVA: 0x0001152B File Offset: 0x0000F72B
			public unsafe static ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060002B1 RID: 689 RVA: 0x00011540 File Offset: 0x0000F740
			// (set) Token: 0x060002B2 RID: 690 RVA: 0x0001156B File Offset: 0x0000F76B
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060002B3 RID: 691 RVA: 0x00011580 File Offset: 0x0000F780
			// (set) Token: 0x060002B4 RID: 692 RVA: 0x000115AB File Offset: 0x0000F7AB
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__38_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__38_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__38_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060002B5 RID: 693 RVA: 0x000115C0 File Offset: 0x0000F7C0
			// (set) Token: 0x060002B6 RID: 694 RVA: 0x000115EB File Offset: 0x0000F7EB
			public unsafe static Func<KeyValuePair<string, IParseFieldOperation>, string> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, IParseFieldOperation>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060002B7 RID: 695 RVA: 0x00011600 File Offset: 0x0000F800
			// (set) Token: 0x060002B8 RID: 696 RVA: 0x0001162B File Offset: 0x0000F82B
			public unsafe static Func<KeyValuePair<string, IParseFieldOperation>, IParseFieldOperation> __9__39_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__39_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, IParseFieldOperation>, IParseFieldOperation>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__39_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060002B9 RID: 697 RVA: 0x00011640 File Offset: 0x0000F840
			// (set) Token: 0x060002BA RID: 698 RVA: 0x0001166B File Offset: 0x0000F86B
			public unsafe static Func<ParseObject, bool> __9__44_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__44_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__44_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060002BB RID: 699 RVA: 0x00011680 File Offset: 0x0000F880
			// (set) Token: 0x060002BC RID: 700 RVA: 0x000116AB File Offset: 0x0000F8AB
			public unsafe static Func<ParseObject, bool> __9__45_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x060002BD RID: 701 RVA: 0x000116C0 File Offset: 0x0000F8C0
			// (set) Token: 0x060002BE RID: 702 RVA: 0x000116EB File Offset: 0x0000F8EB
			public unsafe static Func<ParseObject, string> __9__45_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060002BF RID: 703 RVA: 0x00011700 File Offset: 0x0000F900
			// (set) Token: 0x060002C0 RID: 704 RVA: 0x0001172B File Offset: 0x0000F92B
			public unsafe static Func<IGrouping<string, ParseObject>, string> __9__45_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGrouping<string, ParseObject>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060002C1 RID: 705 RVA: 0x00011740 File Offset: 0x0000F940
			// (set) Token: 0x060002C2 RID: 706 RVA: 0x0001176B File Offset: 0x0000F96B
			public unsafe static Func<IGrouping<string, ParseObject>, ParseObject> __9__45_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGrouping<string, ParseObject>, ParseObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__45_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x060002C3 RID: 707 RVA: 0x00011780 File Offset: 0x0000F980
			// (set) Token: 0x060002C4 RID: 708 RVA: 0x000117AB File Offset: 0x0000F9AB
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__47_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__47_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__47_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x060002C5 RID: 709 RVA: 0x000117C0 File Offset: 0x0000F9C0
			// (set) Token: 0x060002C6 RID: 710 RVA: 0x000117EB File Offset: 0x0000F9EB
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__47_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__47_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__47_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060002C7 RID: 711 RVA: 0x00011800 File Offset: 0x0000FA00
			// (set) Token: 0x060002C8 RID: 712 RVA: 0x0001182B File Offset: 0x0000FA2B
			public unsafe static Func<ParseFile, bool> __9__53_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseFile, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060002C9 RID: 713 RVA: 0x00011840 File Offset: 0x0000FA40
			// (set) Token: 0x060002CA RID: 714 RVA: 0x0001186B File Offset: 0x0000FA6B
			public unsafe static Func<ParseObject, bool> __9__53_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x060002CB RID: 715 RVA: 0x00011880 File Offset: 0x0000FA80
			// (set) Token: 0x060002CC RID: 716 RVA: 0x000118AB File Offset: 0x0000FAAB
			public unsafe static Func<ParseObject, bool> __9__53_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x060002CD RID: 717 RVA: 0x000118C0 File Offset: 0x0000FAC0
			// (set) Token: 0x060002CE RID: 718 RVA: 0x000118EB File Offset: 0x0000FAEB
			public unsafe static Func<ParseObject, IObjectState> __9__53_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x060002CF RID: 719 RVA: 0x00011900 File Offset: 0x0000FB00
			// (set) Token: 0x060002D0 RID: 720 RVA: 0x0001192B File Offset: 0x0000FB2B
			public unsafe static Func<ParseObject, IDictionary<string, IParseFieldOperation>> __9__53_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, IDictionary<string, IParseFieldOperation>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x060002D1 RID: 721 RVA: 0x00011940 File Offset: 0x0000FB40
			// (set) Token: 0x060002D2 RID: 722 RVA: 0x0001196B File Offset: 0x0000FB6B
			public unsafe static Func<ParseObject, IDictionary<string, IParseFieldOperation>, __f__AnonymousType3<ParseObject, IDictionary<string, IParseFieldOperation>>> __9__53_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, IDictionary<string, IParseFieldOperation>, __f__AnonymousType3<ParseObject, IDictionary<string, IParseFieldOperation>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060002D3 RID: 723 RVA: 0x00011980 File Offset: 0x0000FB80
			// (set) Token: 0x060002D4 RID: 724 RVA: 0x000119AB File Offset: 0x0000FBAB
			public unsafe static Func<ParseObject, IObjectState, __f__AnonymousType4<ParseObject, IObjectState>> __9__53_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, IObjectState, __f__AnonymousType4<ParseObject, IObjectState>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060002D5 RID: 725 RVA: 0x000119C0 File Offset: 0x0000FBC0
			// (set) Token: 0x060002D6 RID: 726 RVA: 0x000119EB File Offset: 0x0000FBEB
			public unsafe static Func<Task<Il2CppReferenceArray<IObjectState>>, Object> __9__53_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Il2CppReferenceArray<IObjectState>>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__53_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060002D7 RID: 727 RVA: 0x00011A00 File Offset: 0x0000FC00
			// (set) Token: 0x060002D8 RID: 728 RVA: 0x00011A2B File Offset: 0x0000FC2B
			public unsafe static Func<ParseObject, bool> __9__71_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__71_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__71_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060002D9 RID: 729 RVA: 0x00011A40 File Offset: 0x0000FC40
			// (set) Token: 0x060002DA RID: 730 RVA: 0x00011A6B File Offset: 0x0000FC6B
			public unsafe static Func<KeyValuePair<string, string>, string> __9__133_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, string>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060002DB RID: 731 RVA: 0x00011A80 File Offset: 0x0000FC80
			// (set) Token: 0x060002DC RID: 732 RVA: 0x00011AAB File Offset: 0x0000FCAB
			public unsafe static Func<string, string> __9__133_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060002DD RID: 733 RVA: 0x00011AC0 File Offset: 0x0000FCC0
			// (set) Token: 0x060002DE RID: 734 RVA: 0x00011AEB File Offset: 0x0000FCEB
			public unsafe static Func<KeyValuePair<string, string>, string, string> __9__133_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, string>, string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2IPObStFuUnique.NativeFieldInfoPtr___9__133_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000212 RID: 530
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000213 RID: 531
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeFieldInfoPtr___9__38_1;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x04000216 RID: 534
			private static readonly IntPtr NativeFieldInfoPtr___9__39_1;

			// Token: 0x04000217 RID: 535
			private static readonly IntPtr NativeFieldInfoPtr___9__44_0;

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeFieldInfoPtr___9__45_0;

			// Token: 0x04000219 RID: 537
			private static readonly IntPtr NativeFieldInfoPtr___9__45_1;

			// Token: 0x0400021A RID: 538
			private static readonly IntPtr NativeFieldInfoPtr___9__45_2;

			// Token: 0x0400021B RID: 539
			private static readonly IntPtr NativeFieldInfoPtr___9__45_3;

			// Token: 0x0400021C RID: 540
			private static readonly IntPtr NativeFieldInfoPtr___9__47_0;

			// Token: 0x0400021D RID: 541
			private static readonly IntPtr NativeFieldInfoPtr___9__47_1;

			// Token: 0x0400021E RID: 542
			private static readonly IntPtr NativeFieldInfoPtr___9__53_0;

			// Token: 0x0400021F RID: 543
			private static readonly IntPtr NativeFieldInfoPtr___9__53_5;

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeFieldInfoPtr___9__53_6;

			// Token: 0x04000221 RID: 545
			private static readonly IntPtr NativeFieldInfoPtr___9__53_10;

			// Token: 0x04000222 RID: 546
			private static readonly IntPtr NativeFieldInfoPtr___9__53_11;

			// Token: 0x04000223 RID: 547
			private static readonly IntPtr NativeFieldInfoPtr___9__53_13;

			// Token: 0x04000224 RID: 548
			private static readonly IntPtr NativeFieldInfoPtr___9__53_14;

			// Token: 0x04000225 RID: 549
			private static readonly IntPtr NativeFieldInfoPtr___9__53_9;

			// Token: 0x04000226 RID: 550
			private static readonly IntPtr NativeFieldInfoPtr___9__71_0;

			// Token: 0x04000227 RID: 551
			private static readonly IntPtr NativeFieldInfoPtr___9__133_0;

			// Token: 0x04000228 RID: 552
			private static readonly IntPtr NativeFieldInfoPtr___9__133_1;

			// Token: 0x04000229 RID: 553
			private static readonly IntPtr NativeFieldInfoPtr___9__133_2;

			// Token: 0x0400022A RID: 554
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400022B RID: 555
			private static readonly IntPtr NativeMethodInfoPtr__MergeFromServer_b__38_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x0400022C RID: 556
			private static readonly IntPtr NativeMethodInfoPtr__MergeFromServer_b__38_1_Internal_Object_KeyValuePair_2_String_Object_0;

			// Token: 0x0400022D RID: 557
			private static readonly IntPtr NativeMethodInfoPtr__MergeFromObject_b__39_0_Internal_String_KeyValuePair_2_String_IParseFieldOperation_0;

			// Token: 0x0400022E RID: 558
			private static readonly IntPtr NativeMethodInfoPtr__MergeFromObject_b__39_1_Internal_IParseFieldOperation_KeyValuePair_2_String_IParseFieldOperation_0;

			// Token: 0x0400022F RID: 559
			private static readonly IntPtr NativeMethodInfoPtr__FindUnsavedChildren_b__44_0_Internal_Boolean_ParseObject_0;

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeMethodInfoPtr__CollectFetchedObjects_b__45_0_Internal_Boolean_ParseObject_0;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeMethodInfoPtr__CollectFetchedObjects_b__45_1_Internal_String_ParseObject_0;

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeMethodInfoPtr__CollectFetchedObjects_b__45_2_Internal_String_IGrouping_2_String_ParseObject_0;

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeMethodInfoPtr__CollectFetchedObjects_b__45_3_Internal_ParseObject_IGrouping_2_String_ParseObject_0;

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeMethodInfoPtr__ServerDataToJSONObjectForSerialization_b__47_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04000235 RID: 565
			private static readonly IntPtr NativeMethodInfoPtr__ServerDataToJSONObjectForSerialization_b__47_1_Internal_Object_KeyValuePair_2_String_Object_0;

			// Token: 0x04000236 RID: 566
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_0_Internal_Boolean_ParseFile_0;

			// Token: 0x04000237 RID: 567
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_5_Internal_Boolean_ParseObject_0;

			// Token: 0x04000238 RID: 568
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_6_Internal_Boolean_ParseObject_0;

			// Token: 0x04000239 RID: 569
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_10_Internal_IObjectState_ParseObject_0;

			// Token: 0x0400023A RID: 570
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_11_Internal_IDictionary_2_String_IParseFieldOperation_ParseObject_0;

			// Token: 0x0400023B RID: 571
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_13_Internal___f__AnonymousType3_2_ParseObject_IDictionary_2_String_IParseFieldOperation_ParseObject_IDictionary_2_String_IParseFieldOperation_0;

			// Token: 0x0400023C RID: 572
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_14_Internal___f__AnonymousType4_2_ParseObject_IObjectState_ParseObject_IObjectState_0;

			// Token: 0x0400023D RID: 573
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__53_9_Internal_Object_Task_1_Il2CppReferenceArray_1_IObjectState_0;

			// Token: 0x0400023E RID: 574
			private static readonly IntPtr NativeMethodInfoPtr__CanBeSerializedAsValue_b__71_0_Internal_Boolean_ParseObject_0;

			// Token: 0x0400023F RID: 575
			private static readonly IntPtr NativeMethodInfoPtr__OnFieldsChanged_b__133_0_Internal_String_KeyValuePair_2_String_String_0;

			// Token: 0x04000240 RID: 576
			private static readonly IntPtr NativeMethodInfoPtr__OnFieldsChanged_b__133_1_Internal_String_String_0;

			// Token: 0x04000241 RID: 577
			private static readonly IntPtr NativeMethodInfoPtr__OnFieldsChanged_b__133_2_Internal_String_KeyValuePair_2_String_String_String_0;

			// Token: 0x04000242 RID: 578
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__139_0_Internal_Boolean_0;
		}

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass43_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaobUnique : Object
		{
			// Token: 0x060002DF RID: 735 RVA: 0x00011B00 File Offset: 0x0000FD00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaobUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E0 RID: 736 RVA: 0x00011B4C File Offset: 0x0000FD4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010674, XrefRangeEnd = 1010675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _DeepTraversalInternal_b__0(string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(k);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeMethodInfoPtr__DeepTraversalInternal_b__0_Internal_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002E1 RID: 737 RVA: 0x00011BBC File Offset: 0x0000FDBC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaobUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass43_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique>.NativeClassPtr, "obj");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique>.NativeClassPtr, 100663701);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeMethodInfoPtr__DeepTraversalInternal_b__0_Internal_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique>.NativeClassPtr, 100663702);
			}

			// Token: 0x060002E2 RID: 738 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaobUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x060002E3 RID: 739 RVA: 0x00011C24 File Offset: 0x0000FE24
			// (set) Token: 0x060002E4 RID: 740 RVA: 0x00011C58 File Offset: 0x0000FE58
			public unsafe ParseObject obj
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeFieldInfoPtr_obj);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaobUnique.NativeFieldInfoPtr_obj), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000243 RID: 579
			private static readonly IntPtr NativeFieldInfoPtr_obj;

			// Token: 0x04000244 RID: 580
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000245 RID: 581
			private static readonly IntPtr NativeMethodInfoPtr__DeepTraversalInternal_b__0_Internal_Object_String_0;
		}

		// Token: 0x0200003F RID: 63
		[ObfuscatedName("Parse.ParseObject/<DeepTraversalInternal>d__43")]
		public sealed class _DeepTraversalInternal_d__43 : Object
		{
			// Token: 0x060002E5 RID: 741 RVA: 0x00011C80 File Offset: 0x0000FE80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DeepTraversalInternal_d__43(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002E6 RID: 742 RVA: 0x00011CE0 File Offset: 0x0000FEE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010675, XrefRangeEnd = 1010686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x00011D24 File Offset: 0x0000FF24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010686, XrefRangeEnd = 1010771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002E8 RID: 744 RVA: 0x00011D74 File Offset: 0x0000FF74
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1010776, RefRangeEnd = 1010777, XrefRangeStart = 1010771, XrefRangeEnd = 1010776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E9 RID: 745 RVA: 0x00011DB8 File Offset: 0x0000FFB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010777, XrefRangeEnd = 1010780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060002EA RID: 746 RVA: 0x00011DFC File Offset: 0x0000FFFC
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002EB RID: 747 RVA: 0x00011E54 File Offset: 0x00010054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010780, XrefRangeEnd = 1010786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060002EC RID: 748 RVA: 0x00011E98 File Offset: 0x00010098
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002ED RID: 749 RVA: 0x00011EF0 File Offset: 0x000100F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010786, XrefRangeEnd = 1010795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Object> System_Collections_Generic_IEnumerable_System_Object__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Object__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Object>>(intPtr3) : null;
			}

			// Token: 0x060002EE RID: 750 RVA: 0x00011F48 File Offset: 0x00010148
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060002EF RID: 751 RVA: 0x00011FA0 File Offset: 0x000101A0
			// Note: this type is marked as 'beforefieldinit'.
			static _DeepTraversalInternal_d__43()
			{
				Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<DeepTraversalInternal>d__43");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr);
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>1__state");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>2__current");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>l__initialThreadId");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_seen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "seen");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__seen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>3__seen");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "root");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>3__root");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_traverseParseObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "traverseParseObjects");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__traverseParseObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>3__traverseParseObjects");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>7__wrap1");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr__i_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<i>5__3");
				ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, "<>7__wrap3");
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663703);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663704);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663705);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663706);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663707);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663708);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663709);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663710);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Object__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663711);
				ParseObject._DeepTraversalInternal_d__43.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject._DeepTraversalInternal_d__43>.NativeClassPtr, 100663712);
			}

			// Token: 0x060002F0 RID: 752 RVA: 0x00002409 File Offset: 0x00000609
			public _DeepTraversalInternal_d__43(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x060002F1 RID: 753 RVA: 0x00012184 File Offset: 0x00010384
			// (set) Token: 0x060002F2 RID: 754 RVA: 0x000121AC File Offset: 0x000103AC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x000121D0 File Offset: 0x000103D0
			// (set) Token: 0x060002F4 RID: 756 RVA: 0x00012204 File Offset: 0x00010404
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x0001222C File Offset: 0x0001042C
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x00012254 File Offset: 0x00010454
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x00012278 File Offset: 0x00010478
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x000122AC File Offset: 0x000104AC
			public unsafe ICollection<Object> seen
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_seen);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_seen), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x000122D4 File Offset: 0x000104D4
			// (set) Token: 0x060002FA RID: 762 RVA: 0x00012308 File Offset: 0x00010508
			public unsafe ICollection<Object> __3__seen
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__seen);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__seen), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x060002FB RID: 763 RVA: 0x00012330 File Offset: 0x00010530
			// (set) Token: 0x060002FC RID: 764 RVA: 0x00012364 File Offset: 0x00010564
			public unsafe Object root
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_root);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_root), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x060002FD RID: 765 RVA: 0x0001238C File Offset: 0x0001058C
			// (set) Token: 0x060002FE RID: 766 RVA: 0x000123C0 File Offset: 0x000105C0
			public unsafe Object __3__root
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__root);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__root), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060002FF RID: 767 RVA: 0x000123E8 File Offset: 0x000105E8
			// (set) Token: 0x06000300 RID: 768 RVA: 0x00012410 File Offset: 0x00010610
			public unsafe bool traverseParseObjects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_traverseParseObjects);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr_traverseParseObjects)) = value;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000301 RID: 769 RVA: 0x00012434 File Offset: 0x00010634
			// (set) Token: 0x06000302 RID: 770 RVA: 0x0001245C File Offset: 0x0001065C
			public unsafe bool __3__traverseParseObjects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__traverseParseObjects);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___3__traverseParseObjects)) = value;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000303 RID: 771 RVA: 0x00012480 File Offset: 0x00010680
			// (set) Token: 0x06000304 RID: 772 RVA: 0x000124B4 File Offset: 0x000106B4
			public unsafe IEnumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06000305 RID: 773 RVA: 0x000124DC File Offset: 0x000106DC
			// (set) Token: 0x06000306 RID: 774 RVA: 0x00012510 File Offset: 0x00010710
			public unsafe Object _i_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr__i_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr__i_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000307 RID: 775 RVA: 0x00012538 File Offset: 0x00010738
			// (set) Token: 0x06000308 RID: 776 RVA: 0x0001256C File Offset: 0x0001076C
			public unsafe IEnumerator<Object> __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___7__wrap3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject._DeepTraversalInternal_d__43.NativeFieldInfoPtr___7__wrap3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000246 RID: 582
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000247 RID: 583
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000248 RID: 584
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000249 RID: 585
			private static readonly IntPtr NativeFieldInfoPtr_seen;

			// Token: 0x0400024A RID: 586
			private static readonly IntPtr NativeFieldInfoPtr___3__seen;

			// Token: 0x0400024B RID: 587
			private static readonly IntPtr NativeFieldInfoPtr_root;

			// Token: 0x0400024C RID: 588
			private static readonly IntPtr NativeFieldInfoPtr___3__root;

			// Token: 0x0400024D RID: 589
			private static readonly IntPtr NativeFieldInfoPtr_traverseParseObjects;

			// Token: 0x0400024E RID: 590
			private static readonly IntPtr NativeFieldInfoPtr___3__traverseParseObjects;

			// Token: 0x0400024F RID: 591
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04000250 RID: 592
			private static readonly IntPtr NativeFieldInfoPtr__i_5__3;

			// Token: 0x04000251 RID: 593
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x04000252 RID: 594
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000253 RID: 595
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000254 RID: 596
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000255 RID: 597
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000256 RID: 598
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x04000257 RID: 599
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000258 RID: 600
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000259 RID: 601
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400025A RID: 602
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Object__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Object_0;

			// Token: 0x0400025B RID: 603
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000040 RID: 64
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass49_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique : Object
		{
			// Token: 0x06000309 RID: 777 RVA: 0x00012594 File Offset: 0x00010794
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600030A RID: 778 RVA: 0x000125E0 File Offset: 0x000107E0
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SaveAsync_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600030B RID: 779 RVA: 0x00012650 File Offset: 0x00010850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010795, XrefRangeEnd = 1010802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IObjectState> _SaveAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_IObjectState_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
				}
			}

			// Token: 0x0600030C RID: 780 RVA: 0x000126C0 File Offset: 0x000108C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010802, XrefRangeEnd = 1010807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IObjectState> _SaveAsync_b__2(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__SaveAsync_b__2_Internal_Task_1_IObjectState_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
				}
			}

			// Token: 0x0600030D RID: 781 RVA: 0x00012730 File Offset: 0x00010930
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass49_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_toAwait = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, "toAwait");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_currentOperations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, "currentOperations");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_sessionToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, "sessionToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, 100663713);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, 100663714);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_IObjectState_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, 100663715);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeMethodInfoPtr__SaveAsync_b__2_Internal_Task_1_IObjectState_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique>.NativeClassPtr, 100663716);
			}

			// Token: 0x0600030E RID: 782 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x0600030F RID: 783 RVA: 0x00012810 File Offset: 0x00010A10
			// (set) Token: 0x06000310 RID: 784 RVA: 0x00012844 File Offset: 0x00010A44
			public unsafe Task toAwait
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_toAwait);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_toAwait), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000311 RID: 785 RVA: 0x0001286C File Offset: 0x00010A6C
			// (set) Token: 0x06000312 RID: 786 RVA: 0x000128A0 File Offset: 0x00010AA0
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000313 RID: 787 RVA: 0x000128C8 File Offset: 0x00010AC8
			// (set) Token: 0x06000314 RID: 788 RVA: 0x000128FC File Offset: 0x00010AFC
			public unsafe IDictionary<string, IParseFieldOperation> currentOperations
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_currentOperations);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseFieldOperation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_currentOperations), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x06000315 RID: 789 RVA: 0x00012924 File Offset: 0x00010B24
			// (set) Token: 0x06000316 RID: 790 RVA: 0x0001294D File Offset: 0x00010B4D
			public unsafe string sessionToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_sessionToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_sessionToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x06000317 RID: 791 RVA: 0x00012974 File Offset: 0x00010B74
			// (set) Token: 0x06000318 RID: 792 RVA: 0x000129A6 File Offset: 0x00010BA6
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedTatoPaID2StIPcuseStUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400025C RID: 604
			private static readonly IntPtr NativeFieldInfoPtr_toAwait;

			// Token: 0x0400025D RID: 605
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x0400025E RID: 606
			private static readonly IntPtr NativeFieldInfoPtr_currentOperations;

			// Token: 0x0400025F RID: 607
			private static readonly IntPtr NativeFieldInfoPtr_sessionToken;

			// Token: 0x04000260 RID: 608
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000261 RID: 609
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000262 RID: 610
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0;

			// Token: 0x04000263 RID: 611
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_1_IObjectState_Task_0;

			// Token: 0x04000264 RID: 612
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__2_Internal_Task_1_IObjectState_Task_1_IObjectState_0;
		}

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass51_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0 : Object
		{
			// Token: 0x06000319 RID: 793 RVA: 0x000129DC File Offset: 0x00010BDC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600031A RID: 794 RVA: 0x00012A28 File Offset: 0x00010C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010807, XrefRangeEnd = 1010808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SaveAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600031B RID: 795 RVA: 0x00012A98 File Offset: 0x00010C98
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass51_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, 100663717);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, 100663718);
			}

			// Token: 0x0600031C RID: 796 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x0600031D RID: 797 RVA: 0x00012B14 File Offset: 0x00010D14
			// (set) Token: 0x0600031E RID: 798 RVA: 0x00012B48 File Offset: 0x00010D48
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x0600031F RID: 799 RVA: 0x00012B70 File Offset: 0x00010D70
			// (set) Token: 0x06000320 RID: 800 RVA: 0x00012BA2 File Offset: 0x00010DA2
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000265 RID: 613
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x04000266 RID: 614
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000267 RID: 615
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000268 RID: 616
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0;
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass52_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique : Object
		{
			// Token: 0x06000321 RID: 801 RVA: 0x00012BD8 File Offset: 0x00010DD8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000322 RID: 802 RVA: 0x00012C24 File Offset: 0x00010E24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010808, XrefRangeEnd = 1010822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IObjectState> _FetchAsyncInternal_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeMethodInfoPtr__FetchAsyncInternal_b__0_Internal_Task_1_IObjectState_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
				}
			}

			// Token: 0x06000323 RID: 803 RVA: 0x00012C94 File Offset: 0x00010E94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010822, XrefRangeEnd = 1010825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseObject _FetchAsyncInternal_b__1(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeMethodInfoPtr__FetchAsyncInternal_b__1_Internal_ParseObject_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
				}
			}

			// Token: 0x06000324 RID: 804 RVA: 0x00012D04 File Offset: 0x00010F04
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass52_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr, 100663719);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeMethodInfoPtr__FetchAsyncInternal_b__0_Internal_Task_1_IObjectState_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr, 100663720);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeMethodInfoPtr__FetchAsyncInternal_b__1_Internal_ParseObject_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique>.NativeClassPtr, 100663721);
			}

			// Token: 0x06000325 RID: 805 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000326 RID: 806 RVA: 0x00012D94 File Offset: 0x00010F94
			// (set) Token: 0x06000327 RID: 807 RVA: 0x00012DC8 File Offset: 0x00010FC8
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000328 RID: 808 RVA: 0x00012DF0 File Offset: 0x00010FF0
			// (set) Token: 0x06000329 RID: 809 RVA: 0x00012E22 File Offset: 0x00011022
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1IO_tTaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000269 RID: 617
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x0400026A RID: 618
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400026B RID: 619
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400026C RID: 620
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsyncInternal_b__0_Internal_Task_1_IObjectState_Task_0;

			// Token: 0x0400026D RID: 621
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsyncInternal_b__1_Internal_ParseObject_Task_1_IObjectState_0;
		}

		// Token: 0x02000043 RID: 67
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass53_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique : Object
		{
			// Token: 0x0600032A RID: 810 RVA: 0x00012E58 File Offset: 0x00011058
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600032B RID: 811 RVA: 0x00012EA4 File Offset: 0x000110A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010825, XrefRangeEnd = 1010827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _DeepSaveAsync_b__1(ParseFile f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeMethodInfoPtr__DeepSaveAsync_b__1_Internal_Task_ParseFile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600032C RID: 812 RVA: 0x00012F14 File Offset: 0x00011114
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010827, XrefRangeEnd = 1010853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _DeepSaveAsync_b__2(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeMethodInfoPtr__DeepSaveAsync_b__2_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600032D RID: 813 RVA: 0x00012F84 File Offset: 0x00011184
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass53_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_uniqueObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr, "uniqueObjects");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_sessionToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr, "sessionToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr, 100663722);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeMethodInfoPtr__DeepSaveAsync_b__1_Internal_Task_ParseFile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr, 100663723);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeMethodInfoPtr__DeepSaveAsync_b__2_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>.NativeClassPtr, 100663724);
			}

			// Token: 0x0600032E RID: 814 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x0600032F RID: 815 RVA: 0x00013028 File Offset: 0x00011228
			// (set) Token: 0x06000330 RID: 816 RVA: 0x0001305A File Offset: 0x0001125A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000331 RID: 817 RVA: 0x00013090 File Offset: 0x00011290
			// (set) Token: 0x06000332 RID: 818 RVA: 0x000130C4 File Offset: 0x000112C4
			public unsafe HashSet<ParseObject> uniqueObjects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_uniqueObjects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ParseObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_uniqueObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000333 RID: 819 RVA: 0x000130EC File Offset: 0x000112EC
			// (set) Token: 0x06000334 RID: 820 RVA: 0x00013115 File Offset: 0x00011315
			public unsafe string sessionToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_sessionToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique.NativeFieldInfoPtr_sessionToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeFieldInfoPtr_uniqueObjects;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeFieldInfoPtr_sessionToken;

			// Token: 0x04000271 RID: 625
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__1_Internal_Task_ParseFile_0;

			// Token: 0x04000273 RID: 627
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__2_Internal_Task_Task_0;
		}

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass53_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique : Object
		{
			// Token: 0x06000335 RID: 821 RVA: 0x0001313C File Offset: 0x0001133C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000336 RID: 822 RVA: 0x00013188 File Offset: 0x00011388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010853, XrefRangeEnd = 1010862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<bool> _DeepSaveAsync_b__3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeMethodInfoPtr__DeepSaveAsync_b__3_Internal_Task_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
			}

			// Token: 0x06000337 RID: 823 RVA: 0x000131E0 File Offset: 0x000113E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010862, XrefRangeEnd = 1010928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _DeepSaveAsync_b__4()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeMethodInfoPtr__DeepSaveAsync_b__4_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x06000338 RID: 824 RVA: 0x00013238 File Offset: 0x00011438
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass53_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeFieldInfoPtr_remaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr, "remaining");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr, "CS$<>8__locals1");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr, 100663725);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeMethodInfoPtr__DeepSaveAsync_b__3_Internal_Task_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr, 100663726);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeMethodInfoPtr__DeepSaveAsync_b__4_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>.NativeClassPtr, 100663727);
			}

			// Token: 0x06000339 RID: 825 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x0600033A RID: 826 RVA: 0x000132C8 File Offset: 0x000114C8
			// (set) Token: 0x0600033B RID: 827 RVA: 0x000132FC File Offset: 0x000114FC
			public unsafe IEnumerable<ParseObject> remaining
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeFieldInfoPtr_remaining);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<ParseObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeFieldInfoPtr_remaining), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600033C RID: 828 RVA: 0x00013324 File Offset: 0x00011524
			// (set) Token: 0x0600033D RID: 829 RVA: 0x00013358 File Offset: 0x00011558
			public unsafe ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique field_Public_ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000274 RID: 628
			private static readonly IntPtr NativeFieldInfoPtr_remaining;

			// Token: 0x04000275 RID: 629
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaHa1PaunStseUnique_0;

			// Token: 0x04000276 RID: 630
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000277 RID: 631
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__3_Internal_Task_1_Boolean_0;

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__4_Internal_Task_0;
		}

		// Token: 0x02000045 RID: 69
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass53_2")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique : Object
		{
			// Token: 0x0600033E RID: 830 RVA: 0x00013380 File Offset: 0x00011580
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600033F RID: 831 RVA: 0x000133CC File Offset: 0x000115CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010928, XrefRangeEnd = 1010960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Object> _DeepSaveAsync_b__7(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeMethodInfoPtr__DeepSaveAsync_b__7_Internal_Task_1_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Object>>(intPtr3) : null;
				}
			}

			// Token: 0x06000340 RID: 832 RVA: 0x0001343C File Offset: 0x0001163C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1010960, XrefRangeEnd = 1011034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Il2CppReferenceArray<IObjectState>> _DeepSaveAsync_b__8(Task __)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(__);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeMethodInfoPtr__DeepSaveAsync_b__8_Internal_Task_1_Il2CppReferenceArray_1_IObjectState_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<IObjectState>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000341 RID: 833 RVA: 0x000134AC File Offset: 0x000116AC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass53_2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr, "current");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr, "CS$<>8__locals2");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr___9__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr, "<>9__8");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr, 100663728);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeMethodInfoPtr__DeepSaveAsync_b__7_Internal_Task_1_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr, 100663729);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeMethodInfoPtr__DeepSaveAsync_b__8_Internal_Task_1_Il2CppReferenceArray_1_IObjectState_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>.NativeClassPtr, 100663730);
			}

			// Token: 0x06000342 RID: 834 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000343 RID: 835 RVA: 0x00013550 File Offset: 0x00011750
			// (set) Token: 0x06000344 RID: 836 RVA: 0x00013584 File Offset: 0x00011784
			public unsafe List<ParseObject> current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr_current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ParseObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr_current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000345 RID: 837 RVA: 0x000135AC File Offset: 0x000117AC
			// (set) Token: 0x06000346 RID: 838 RVA: 0x000135E0 File Offset: 0x000117E0
			public unsafe ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique field_Public_ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000347 RID: 839 RVA: 0x00013608 File Offset: 0x00011808
			// (set) Token: 0x06000348 RID: 840 RVA: 0x0001363C File Offset: 0x0001183C
			public unsafe Func<Task, Task<Il2CppReferenceArray<IObjectState>>> __9__8
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr___9__8);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task<Il2CppReferenceArray<IObjectState>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique.NativeFieldInfoPtr___9__8), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeFieldInfoPtr_current;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1PareObUnique_0;

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeFieldInfoPtr___9__8;

			// Token: 0x0400027C RID: 636
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400027D RID: 637
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__7_Internal_Task_1_Object_Task_0;

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__8_Internal_Task_1_Il2CppReferenceArray_1_IObjectState_Task_0;
		}

		// Token: 0x02000046 RID: 70
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass53_3")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique : Object
		{
			// Token: 0x06000349 RID: 841 RVA: 0x00013664 File Offset: 0x00011864
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600034A RID: 842 RVA: 0x000136B0 File Offset: 0x000118B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011034, XrefRangeEnd = 1011115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Il2CppReferenceArray<IObjectState>> _DeepSaveAsync_b__12(Task<Il2CppReferenceArray<IObjectState>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeMethodInfoPtr__DeepSaveAsync_b__12_Internal_Task_1_Il2CppReferenceArray_1_IObjectState_Task_1_Il2CppReferenceArray_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<IObjectState>>>(intPtr3) : null;
				}
			}

			// Token: 0x0600034B RID: 843 RVA: 0x00013720 File Offset: 0x00011920
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass53_3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeFieldInfoPtr_operationsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr, "operationsList");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr, "CS$<>8__locals3");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr, 100663731);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeMethodInfoPtr__DeepSaveAsync_b__12_Internal_Task_1_Il2CppReferenceArray_1_IObjectState_Task_1_Il2CppReferenceArray_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique>.NativeClassPtr, 100663732);
			}

			// Token: 0x0600034C RID: 844 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x0600034D RID: 845 RVA: 0x0001379C File Offset: 0x0001199C
			// (set) Token: 0x0600034E RID: 846 RVA: 0x000137D0 File Offset: 0x000119D0
			public unsafe List<IDictionary<string, IParseFieldOperation>> operationsList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeFieldInfoPtr_operationsList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IDictionary<string, IParseFieldOperation>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeFieldInfoPtr_operationsList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x0600034F RID: 847 RVA: 0x000137F8 File Offset: 0x000119F8
			// (set) Token: 0x06000350 RID: 848 RVA: 0x0001382C File Offset: 0x00011A2C
			public unsafe ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique field_Public_ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedLi1ID2StIPopObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400027F RID: 639
			private static readonly IntPtr NativeFieldInfoPtr_operationsList;

			// Token: 0x04000280 RID: 640
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedLi1PacuObFu2TaIOTaUnique_0;

			// Token: 0x04000281 RID: 641
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000282 RID: 642
			private static readonly IntPtr NativeMethodInfoPtr__DeepSaveAsync_b__12_Internal_Task_1_Il2CppReferenceArray_1_IObjectState_Task_1_Il2CppReferenceArray_1_IObjectState_0;
		}

		// Token: 0x02000047 RID: 71
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass56_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0 : Object
		{
			// Token: 0x06000351 RID: 849 RVA: 0x00013854 File Offset: 0x00011A54
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000352 RID: 850 RVA: 0x000138A0 File Offset: 0x00011AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011115, XrefRangeEnd = 1011116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseObject> _FetchAsyncInternal_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeMethodInfoPtr__FetchAsyncInternal_b__0_Internal_Task_1_ParseObject_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
				}
			}

			// Token: 0x06000353 RID: 851 RVA: 0x00013910 File Offset: 0x00011B10
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass56_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr, 100663733);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeMethodInfoPtr__FetchAsyncInternal_b__0_Internal_Task_1_ParseObject_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0>.NativeClassPtr, 100663734);
			}

			// Token: 0x06000354 RID: 852 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x06000355 RID: 853 RVA: 0x0001398C File Offset: 0x00011B8C
			// (set) Token: 0x06000356 RID: 854 RVA: 0x000139C0 File Offset: 0x00011BC0
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x06000357 RID: 855 RVA: 0x000139E8 File Offset: 0x00011BE8
			// (set) Token: 0x06000358 RID: 856 RVA: 0x00013A1A File Offset: 0x00011C1A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa0.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000283 RID: 643
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x04000284 RID: 644
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000286 RID: 646
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsyncInternal_b__0_Internal_Task_1_ParseObject_Task_0;
		}

		// Token: 0x02000048 RID: 72
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass58_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1 : Object
		{
			// Token: 0x06000359 RID: 857 RVA: 0x00013A50 File Offset: 0x00011C50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600035A RID: 858 RVA: 0x00013A9C File Offset: 0x00011C9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011116, XrefRangeEnd = 1011124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseObject> _FetchIfNeededAsyncInternal_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeMethodInfoPtr__FetchIfNeededAsyncInternal_b__0_Internal_Task_1_ParseObject_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
				}
			}

			// Token: 0x0600035B RID: 859 RVA: 0x00013B0C File Offset: 0x00011D0C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass58_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr, 100663735);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeMethodInfoPtr__FetchIfNeededAsyncInternal_b__0_Internal_Task_1_ParseObject_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1>.NativeClassPtr, 100663736);
			}

			// Token: 0x0600035C RID: 860 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x0600035D RID: 861 RVA: 0x00013B88 File Offset: 0x00011D88
			// (set) Token: 0x0600035E RID: 862 RVA: 0x00013BBC File Offset: 0x00011DBC
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x0600035F RID: 863 RVA: 0x00013BE4 File Offset: 0x00011DE4
			// (set) Token: 0x06000360 RID: 864 RVA: 0x00013C16 File Offset: 0x00011E16
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTa1toPaTa1.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x04000288 RID: 648
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000289 RID: 649
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400028A RID: 650
			private static readonly IntPtr NativeMethodInfoPtr__FetchIfNeededAsyncInternal_b__0_Internal_Task_1_ParseObject_Task_0;
		}

		// Token: 0x02000049 RID: 73
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass60_0`1")]
		public sealed class __c__DisplayClass60_0<T> : Object where T : ParseObject
		{
			// Token: 0x06000361 RID: 865 RVA: 0x00013C4C File Offset: 0x00011E4C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass60_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass60_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000362 RID: 866 RVA: 0x00013C98 File Offset: 0x00011E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011124, XrefRangeEnd = 1011127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IEnumerable<T>> _FetchAllIfNeededAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass60_0<T>.NativeMethodInfoPtr__FetchAllIfNeededAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000363 RID: 867 RVA: 0x00013D08 File Offset: 0x00011F08
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass60_0()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass60_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass60_0<T>.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr, "objects");
				ParseObject.__c__DisplayClass60_0<T>.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr, "cancellationToken");
				ParseObject.__c__DisplayClass60_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr, 100663737);
				ParseObject.__c__DisplayClass60_0<T>.NativeMethodInfoPtr__FetchAllIfNeededAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass60_0<T>>.NativeClassPtr, 100663738);
			}

			// Token: 0x06000364 RID: 868 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass60_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06000365 RID: 869 RVA: 0x00013DC0 File Offset: 0x00011FC0
			// (set) Token: 0x06000366 RID: 870 RVA: 0x00013DF4 File Offset: 0x00011FF4
			public unsafe IEnumerable<T> objects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass60_0<T>.NativeFieldInfoPtr_objects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass60_0<T>.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06000367 RID: 871 RVA: 0x00013E1C File Offset: 0x0001201C
			// (set) Token: 0x06000368 RID: 872 RVA: 0x00013E4E File Offset: 0x0001204E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass60_0<T>.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass60_0<T>.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400028B RID: 651
			private static readonly IntPtr NativeFieldInfoPtr_objects;

			// Token: 0x0400028C RID: 652
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400028D RID: 653
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400028E RID: 654
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllIfNeededAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0;
		}

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass62_0`1")]
		public sealed class __c__DisplayClass62_0<T> : Object where T : ParseObject
		{
			// Token: 0x06000369 RID: 873 RVA: 0x00013E84 File Offset: 0x00012084
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass62_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass62_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600036A RID: 874 RVA: 0x00013ED0 File Offset: 0x000120D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011127, XrefRangeEnd = 1011130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IEnumerable<T>> _FetchAllAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass62_0<T>.NativeMethodInfoPtr__FetchAllAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
				}
			}

			// Token: 0x0600036B RID: 875 RVA: 0x00013F40 File Offset: 0x00012140
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass62_0()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass62_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass62_0<T>.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr, "objects");
				ParseObject.__c__DisplayClass62_0<T>.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr, "cancellationToken");
				ParseObject.__c__DisplayClass62_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr, 100663739);
				ParseObject.__c__DisplayClass62_0<T>.NativeMethodInfoPtr__FetchAllAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass62_0<T>>.NativeClassPtr, 100663740);
			}

			// Token: 0x0600036C RID: 876 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass62_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x0600036D RID: 877 RVA: 0x00013FF8 File Offset: 0x000121F8
			// (set) Token: 0x0600036E RID: 878 RVA: 0x0001402C File Offset: 0x0001222C
			public unsafe IEnumerable<T> objects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass62_0<T>.NativeFieldInfoPtr_objects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass62_0<T>.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x0600036F RID: 879 RVA: 0x00014054 File Offset: 0x00012254
			// (set) Token: 0x06000370 RID: 880 RVA: 0x00014086 File Offset: 0x00012286
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass62_0<T>.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass62_0<T>.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400028F RID: 655
			private static readonly IntPtr NativeFieldInfoPtr_objects;

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000291 RID: 657
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass63_0`1")]
		public sealed class __c__DisplayClass63_0<T> : Object where T : ParseObject
		{
			// Token: 0x06000371 RID: 881 RVA: 0x000140BC File Offset: 0x000122BC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass63_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000372 RID: 882 RVA: 0x00014108 File Offset: 0x00012308
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011130, XrefRangeEnd = 1011238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IEnumerable<T>> _FetchAllInternalAsync_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000373 RID: 883 RVA: 0x00014178 File Offset: 0x00012378
			[CallerCount(0)]
			public unsafe bool _FetchAllInternalAsync_b__2(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__2_Internal_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000374 RID: 884 RVA: 0x00014220 File Offset: 0x00012420
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011238, XrefRangeEnd = 1011263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType5<string, Task<IEnumerable<ParseObject>>> _FetchAllInternalAsync_b__6(IGrouping<string, string> classGroup)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(classGroup);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__6_Internal___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_IGrouping_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000375 RID: 885 RVA: 0x00014290 File Offset: 0x00012490
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass63_0()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass63_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, "objects");
				ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_force = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, "force");
				ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, "cancellationToken");
				ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, "<>9__2");
				ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr___9__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, "<>9__6");
				ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, 100663741);
				ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, 100663742);
				ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__2_Internal_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, 100663743);
				ParseObject.__c__DisplayClass63_0<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__6_Internal___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_IGrouping_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_0<T>>.NativeClassPtr, 100663744);
			}

			// Token: 0x06000376 RID: 886 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass63_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000377 RID: 887 RVA: 0x000143AC File Offset: 0x000125AC
			// (set) Token: 0x06000378 RID: 888 RVA: 0x000143E0 File Offset: 0x000125E0
			public unsafe IEnumerable<T> objects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_objects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x06000379 RID: 889 RVA: 0x00014408 File Offset: 0x00012608
			// (set) Token: 0x0600037A RID: 890 RVA: 0x00014430 File Offset: 0x00012630
			public unsafe bool force
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_force);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_force)) = value;
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600037B RID: 891 RVA: 0x00014454 File Offset: 0x00012654
			// (set) Token: 0x0600037C RID: 892 RVA: 0x00014486 File Offset: 0x00012686
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600037D RID: 893 RVA: 0x000144BC File Offset: 0x000126BC
			// (set) Token: 0x0600037E RID: 894 RVA: 0x000144F0 File Offset: 0x000126F0
			public unsafe Func<T, bool> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x0600037F RID: 895 RVA: 0x00014518 File Offset: 0x00012718
			// (set) Token: 0x06000380 RID: 896 RVA: 0x0001454C File Offset: 0x0001274C
			public unsafe Func<IGrouping<string, string>, __f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>> __9__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr___9__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGrouping<string, string>, __f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_0<T>.NativeFieldInfoPtr___9__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeFieldInfoPtr_objects;

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeFieldInfoPtr_force;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000296 RID: 662
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x04000297 RID: 663
			private static readonly IntPtr NativeFieldInfoPtr___9__6;

			// Token: 0x04000298 RID: 664
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000299 RID: 665
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__0_Internal_Task_1_IEnumerable_1_T_Task_0;

			// Token: 0x0400029A RID: 666
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__2_Internal_Boolean_T_0;

			// Token: 0x0400029B RID: 667
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__6_Internal___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_IGrouping_2_String_String_0;
		}

		// Token: 0x0200004C RID: 76
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass63_1`1")]
		public sealed class __c__DisplayClass63_1<T> : Object where T : ParseObject
		{
			// Token: 0x06000381 RID: 897 RVA: 0x00014574 File Offset: 0x00012774
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass63_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_1<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000382 RID: 898 RVA: 0x000145C0 File Offset: 0x000127C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011263, XrefRangeEnd = 1011319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<T> _FetchAllInternalAsync_b__9(Task<Il2CppReferenceArray<IEnumerable<ParseObject>>> __)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(__);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_1<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__9_Internal_IEnumerable_1_T_Task_1_Il2CppReferenceArray_1_IEnumerable_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
				}
			}

			// Token: 0x06000383 RID: 899 RVA: 0x00014630 File Offset: 0x00012830
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011319, XrefRangeEnd = 1011327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<ParseObject> _FetchAllInternalAsync_b__10(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass63_1<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__10_Internal_IEnumerable_1_ParseObject_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr2;
					return (intPtr4 != 0) ? Il2CppObjectPool.Get<IEnumerable<ParseObject>>(intPtr4) : null;
				}
			}

			// Token: 0x06000384 RID: 900 RVA: 0x000146DC File Offset: 0x000128DC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass63_1()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass63_1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_objectsToFetch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, "objectsToFetch");
				ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_findsByClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, "findsByClass");
				ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_field_Public___c__DisplayClass63_0_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, "CS$<>8__locals1");
				ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr___9__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, "<>9__10");
				ParseObject.__c__DisplayClass63_1<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, 100663745);
				ParseObject.__c__DisplayClass63_1<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__9_Internal_IEnumerable_1_T_Task_1_Il2CppReferenceArray_1_IEnumerable_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, 100663746);
				ParseObject.__c__DisplayClass63_1<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__10_Internal_IEnumerable_1_ParseObject_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass63_1<T>>.NativeClassPtr, 100663747);
			}

			// Token: 0x06000385 RID: 901 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass63_1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000386 RID: 902 RVA: 0x000147D0 File Offset: 0x000129D0
			// (set) Token: 0x06000387 RID: 903 RVA: 0x00014804 File Offset: 0x00012A04
			public unsafe List<T> objectsToFetch
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_objectsToFetch);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_objectsToFetch), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000388 RID: 904 RVA: 0x0001482C File Offset: 0x00012A2C
			// (set) Token: 0x06000389 RID: 905 RVA: 0x00014860 File Offset: 0x00012A60
			public unsafe Dictionary<string, Task<IEnumerable<ParseObject>>> findsByClass
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_findsByClass);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Task<IEnumerable<ParseObject>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_findsByClass), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x0600038A RID: 906 RVA: 0x00014888 File Offset: 0x00012A88
			// (set) Token: 0x0600038B RID: 907 RVA: 0x000148BC File Offset: 0x00012ABC
			public unsafe ParseObject.__c__DisplayClass63_0<T> field_Public___c__DisplayClass63_0_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_field_Public___c__DisplayClass63_0_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.__c__DisplayClass63_0<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr_field_Public___c__DisplayClass63_0_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x0600038C RID: 908 RVA: 0x000148E4 File Offset: 0x00012AE4
			// (set) Token: 0x0600038D RID: 909 RVA: 0x00014918 File Offset: 0x00012B18
			public unsafe Func<T, IEnumerable<ParseObject>> __9__10
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr___9__10);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, IEnumerable<ParseObject>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass63_1<T>.NativeFieldInfoPtr___9__10), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400029C RID: 668
			private static readonly IntPtr NativeFieldInfoPtr_objectsToFetch;

			// Token: 0x0400029D RID: 669
			private static readonly IntPtr NativeFieldInfoPtr_findsByClass;

			// Token: 0x0400029E RID: 670
			private static readonly IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass63_0_1_T_0;

			// Token: 0x0400029F RID: 671
			private static readonly IntPtr NativeFieldInfoPtr___9__10;

			// Token: 0x040002A0 RID: 672
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002A1 RID: 673
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__9_Internal_IEnumerable_1_T_Task_1_Il2CppReferenceArray_1_IEnumerable_1_ParseObject_0;

			// Token: 0x040002A2 RID: 674
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__10_Internal_IEnumerable_1_ParseObject_T_0;
		}

		// Token: 0x0200004D RID: 77
		[ObfuscatedName("Parse.ParseObject/<>c__63`1")]
		[Serializable]
		public sealed class __c__63<T> : Object where T : ParseObject
		{
			// Token: 0x0600038E RID: 910 RVA: 0x00014940 File Offset: 0x00012B40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__63()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600038F RID: 911 RVA: 0x0001498C File Offset: 0x00012B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011327, XrefRangeEnd = 1011330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FetchAllInternalAsync_b__63_1(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_1_Internal_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000390 RID: 912 RVA: 0x00014A34 File Offset: 0x00012C34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011330, XrefRangeEnd = 1011332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _FetchAllInternalAsync_b__63_3(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_3_Internal_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.Il2CppStringToManaged(intPtr2);
				}
			}

			// Token: 0x06000391 RID: 913 RVA: 0x00014AD4 File Offset: 0x00012CD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011332, XrefRangeEnd = 1011334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _FetchAllInternalAsync_b__63_4(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_4_Internal_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.Il2CppStringToManaged(intPtr2);
				}
			}

			// Token: 0x06000392 RID: 914 RVA: 0x00014B74 File Offset: 0x00012D74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011334, XrefRangeEnd = 1011337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FetchAllInternalAsync_b__63_5(IGrouping<string, string> classGroup)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(classGroup);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_5_Internal_Boolean_IGrouping_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000393 RID: 915 RVA: 0x00014BDC File Offset: 0x00012DDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011337, XrefRangeEnd = 1011338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _FetchAllInternalAsync_b__63_7(__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_7_Internal_String___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000394 RID: 916 RVA: 0x00014C40 File Offset: 0x00012E40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011338, XrefRangeEnd = 1011339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IEnumerable<ParseObject>> _FetchAllInternalAsync_b__63_8(__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_8_Internal_Task_1_IEnumerable_1_ParseObject___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<ParseObject>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000395 RID: 917 RVA: 0x00014CB0 File Offset: 0x00012EB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType6<T, ParseObject> _FetchAllInternalAsync_b__63_11(T obj, ParseObject result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_11_Internal___f__AnonymousType6_2_T_ParseObject_T_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType6<T, ParseObject>>(intPtr4) : null;
			}

			// Token: 0x06000396 RID: 918 RVA: 0x00014D74 File Offset: 0x00012F74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011339, XrefRangeEnd = 1011343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FetchAllInternalAsync_b__63_12(__f__AnonymousType6<T, ParseObject> <>h__TransparentIdentifier0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<>h__TransparentIdentifier0);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_12_Internal_Boolean___f__AnonymousType6_2_T_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000397 RID: 919 RVA: 0x00014DDC File Offset: 0x00012FDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011343, XrefRangeEnd = 1011345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType6<T, ParseObject> _FetchAllInternalAsync_b__63_13(__f__AnonymousType6<T, ParseObject> <>h__TransparentIdentifier0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<>h__TransparentIdentifier0);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_13_Internal___f__AnonymousType6_2_T_ParseObject___f__AnonymousType6_2_T_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType6<T, ParseObject>>(intPtr3) : null;
				}
			}

			// Token: 0x06000398 RID: 920 RVA: 0x00014E4C File Offset: 0x0001304C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__63()
			{
				Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__63`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr);
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_1");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_3");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_4");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_5");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_7");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_8");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_11");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_12");
				ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, "<>9__63_13");
				ParseObject.__c__63<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663749);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_1_Internal_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663750);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_3_Internal_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663751);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_4_Internal_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663752);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_5_Internal_Boolean_IGrouping_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663753);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_7_Internal_String___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663754);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_8_Internal_Task_1_IEnumerable_1_ParseObject___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663755);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_11_Internal___f__AnonymousType6_2_T_ParseObject_T_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663756);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_12_Internal_Boolean___f__AnonymousType6_2_T_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663757);
				ParseObject.__c__63<T>.NativeMethodInfoPtr__FetchAllInternalAsync_b__63_13_Internal___f__AnonymousType6_2_T_ParseObject___f__AnonymousType6_2_T_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__63<T>>.NativeClassPtr, 100663758);
			}

			// Token: 0x06000399 RID: 921 RVA: 0x00002409 File Offset: 0x00000609
			public __c__63(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x0600039A RID: 922 RVA: 0x00015044 File Offset: 0x00013244
			// (set) Token: 0x0600039B RID: 923 RVA: 0x0001506F File Offset: 0x0001326F
			public unsafe static ParseObject.__c__63<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.__c__63<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x0600039C RID: 924 RVA: 0x00015084 File Offset: 0x00013284
			// (set) Token: 0x0600039D RID: 925 RVA: 0x000150AF File Offset: 0x000132AF
			public unsafe static Func<T, bool> __9__63_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x0600039E RID: 926 RVA: 0x000150C4 File Offset: 0x000132C4
			// (set) Token: 0x0600039F RID: 927 RVA: 0x000150EF File Offset: 0x000132EF
			public unsafe static Func<T, string> __9__63_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000108 RID: 264
			// (get) Token: 0x060003A0 RID: 928 RVA: 0x00015104 File Offset: 0x00013304
			// (set) Token: 0x060003A1 RID: 929 RVA: 0x0001512F File Offset: 0x0001332F
			public unsafe static Func<T, string> __9__63_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x060003A2 RID: 930 RVA: 0x00015144 File Offset: 0x00013344
			// (set) Token: 0x060003A3 RID: 931 RVA: 0x0001516F File Offset: 0x0001336F
			public unsafe static Func<IGrouping<string, string>, bool> __9__63_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGrouping<string, string>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x060003A4 RID: 932 RVA: 0x00015184 File Offset: 0x00013384
			// (set) Token: 0x060003A5 RID: 933 RVA: 0x000151AF File Offset: 0x000133AF
			public unsafe static Func<__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>, string> __9__63_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x060003A6 RID: 934 RVA: 0x000151C4 File Offset: 0x000133C4
			// (set) Token: 0x060003A7 RID: 935 RVA: 0x000151EF File Offset: 0x000133EF
			public unsafe static Func<__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>, Task<IEnumerable<ParseObject>>> __9__63_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType5<string, Task<IEnumerable<ParseObject>>>, Task<IEnumerable<ParseObject>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x060003A8 RID: 936 RVA: 0x00015204 File Offset: 0x00013404
			// (set) Token: 0x060003A9 RID: 937 RVA: 0x0001522F File Offset: 0x0001342F
			public unsafe static Func<T, ParseObject, __f__AnonymousType6<T, ParseObject>> __9__63_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, ParseObject, __f__AnonymousType6<T, ParseObject>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x060003AA RID: 938 RVA: 0x00015244 File Offset: 0x00013444
			// (set) Token: 0x060003AB RID: 939 RVA: 0x0001526F File Offset: 0x0001346F
			public unsafe static Func<__f__AnonymousType6<T, ParseObject>, bool> __9__63_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType6<T, ParseObject>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x060003AC RID: 940 RVA: 0x00015284 File Offset: 0x00013484
			// (set) Token: 0x060003AD RID: 941 RVA: 0x000152AF File Offset: 0x000134AF
			public unsafe static Func<__f__AnonymousType6<T, ParseObject>, __f__AnonymousType6<T, ParseObject>> __9__63_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType6<T, ParseObject>, __f__AnonymousType6<T, ParseObject>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__63<T>.NativeFieldInfoPtr___9__63_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002A3 RID: 675
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002A4 RID: 676
			private static readonly IntPtr NativeFieldInfoPtr___9__63_1;

			// Token: 0x040002A5 RID: 677
			private static readonly IntPtr NativeFieldInfoPtr___9__63_3;

			// Token: 0x040002A6 RID: 678
			private static readonly IntPtr NativeFieldInfoPtr___9__63_4;

			// Token: 0x040002A7 RID: 679
			private static readonly IntPtr NativeFieldInfoPtr___9__63_5;

			// Token: 0x040002A8 RID: 680
			private static readonly IntPtr NativeFieldInfoPtr___9__63_7;

			// Token: 0x040002A9 RID: 681
			private static readonly IntPtr NativeFieldInfoPtr___9__63_8;

			// Token: 0x040002AA RID: 682
			private static readonly IntPtr NativeFieldInfoPtr___9__63_11;

			// Token: 0x040002AB RID: 683
			private static readonly IntPtr NativeFieldInfoPtr___9__63_12;

			// Token: 0x040002AC RID: 684
			private static readonly IntPtr NativeFieldInfoPtr___9__63_13;

			// Token: 0x040002AD RID: 685
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002AE RID: 686
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_1_Internal_Boolean_T_0;

			// Token: 0x040002AF RID: 687
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_3_Internal_String_T_0;

			// Token: 0x040002B0 RID: 688
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_4_Internal_String_T_0;

			// Token: 0x040002B1 RID: 689
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_5_Internal_Boolean_IGrouping_2_String_String_0;

			// Token: 0x040002B2 RID: 690
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_7_Internal_String___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_0;

			// Token: 0x040002B3 RID: 691
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_8_Internal_Task_1_IEnumerable_1_ParseObject___f__AnonymousType5_2_String_Task_1_IEnumerable_1_ParseObject_0;

			// Token: 0x040002B4 RID: 692
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_11_Internal___f__AnonymousType6_2_T_ParseObject_T_ParseObject_0;

			// Token: 0x040002B5 RID: 693
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_12_Internal_Boolean___f__AnonymousType6_2_T_ParseObject_0;

			// Token: 0x040002B6 RID: 694
			private static readonly IntPtr NativeMethodInfoPtr__FetchAllInternalAsync_b__63_13_Internal___f__AnonymousType6_2_T_ParseObject___f__AnonymousType6_2_T_ParseObject_0;
		}

		// Token: 0x0200004E RID: 78
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass64_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique : Object
		{
			// Token: 0x060003AE RID: 942 RVA: 0x000152C4 File Offset: 0x000134C4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003AF RID: 943 RVA: 0x00015310 File Offset: 0x00013510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011345, XrefRangeEnd = 1011352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _DeleteAsync_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeMethodInfoPtr__DeleteAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060003B0 RID: 944 RVA: 0x00015380 File Offset: 0x00013580
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011352, XrefRangeEnd = 1011353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DeleteAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeMethodInfoPtr__DeleteAsync_b__1_Internal_Boolean_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B1 RID: 945 RVA: 0x000153E8 File Offset: 0x000135E8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass64_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_sessionToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr, "sessionToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr, 100663759);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeMethodInfoPtr__DeleteAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr, 100663760);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeMethodInfoPtr__DeleteAsync_b__1_Internal_Boolean_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique>.NativeClassPtr, 100663761);
			}

			// Token: 0x060003B2 RID: 946 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x060003B3 RID: 947 RVA: 0x0001548C File Offset: 0x0001368C
			// (set) Token: 0x060003B4 RID: 948 RVA: 0x000154C0 File Offset: 0x000136C0
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x060003B5 RID: 949 RVA: 0x000154E8 File Offset: 0x000136E8
			// (set) Token: 0x060003B6 RID: 950 RVA: 0x00015511 File Offset: 0x00013711
			public unsafe string sessionToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_sessionToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_sessionToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060003B7 RID: 951 RVA: 0x00015538 File Offset: 0x00013738
			// (set) Token: 0x060003B8 RID: 952 RVA: 0x0001556A File Offset: 0x0001376A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaStseCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040002B7 RID: 695
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x040002B8 RID: 696
			private static readonly IntPtr NativeFieldInfoPtr_sessionToken;

			// Token: 0x040002B9 RID: 697
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040002BA RID: 698
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002BB RID: 699
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAsync_b__0_Internal_Task_Task_0;

			// Token: 0x040002BC RID: 700
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAsync_b__1_Internal_Boolean_Task_0;
		}

		// Token: 0x0200004F RID: 79
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass66_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1 : Object
		{
			// Token: 0x060003B9 RID: 953 RVA: 0x000155A0 File Offset: 0x000137A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003BA RID: 954 RVA: 0x000155EC File Offset: 0x000137EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011353, XrefRangeEnd = 1011355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _DeleteAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__DeleteAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060003BB RID: 955 RVA: 0x0001565C File Offset: 0x0001385C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass66_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_field_Public_ParseObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, "<>4__this");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, "cancellationToken");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, 100663762);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__DeleteAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, 100663763);
			}

			// Token: 0x060003BC RID: 956 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060003BD RID: 957 RVA: 0x000156D8 File Offset: 0x000138D8
			// (set) Token: 0x060003BE RID: 958 RVA: 0x0001570C File Offset: 0x0001390C
			public unsafe ParseObject field_Public_ParseObject_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_field_Public_ParseObject_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_field_Public_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060003BF RID: 959 RVA: 0x00015734 File Offset: 0x00013934
			// (set) Token: 0x060003C0 RID: 960 RVA: 0x00015766 File Offset: 0x00013966
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040002BD RID: 701
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseObject_0;

			// Token: 0x040002BE RID: 702
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040002BF RID: 703
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002C0 RID: 704
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAsync_b__0_Internal_Task_Task_0;
		}

		// Token: 0x02000050 RID: 80
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass68_0`1")]
		public sealed class __c__DisplayClass68_0<T> : Object where T : ParseObject
		{
			// Token: 0x060003C1 RID: 961 RVA: 0x0001579C File Offset: 0x0001399C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass68_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass68_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x000157E8 File Offset: 0x000139E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011355, XrefRangeEnd = 1011395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Object> _DeleteAllAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass68_0<T>.NativeMethodInfoPtr__DeleteAllAsync_b__0_Internal_Task_1_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Object>>(intPtr3) : null;
				}
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x00015858 File Offset: 0x00013A58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011395, XrefRangeEnd = 1011410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _DeleteAllAsync_b__3(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass68_0<T>.NativeMethodInfoPtr__DeleteAllAsync_b__3_Internal_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x000158C8 File Offset: 0x00013AC8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass68_0()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass68_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr_uniqueObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr, "uniqueObjects");
				ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr, "cancellationToken");
				ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr___9__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr, "<>9__3");
				ParseObject.__c__DisplayClass68_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr, 100663764);
				ParseObject.__c__DisplayClass68_0<T>.NativeMethodInfoPtr__DeleteAllAsync_b__0_Internal_Task_1_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr, 100663765);
				ParseObject.__c__DisplayClass68_0<T>.NativeMethodInfoPtr__DeleteAllAsync_b__3_Internal_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_0<T>>.NativeClassPtr, 100663766);
			}

			// Token: 0x060003C5 RID: 965 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass68_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x000159A8 File Offset: 0x00013BA8
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x000159DC File Offset: 0x00013BDC
			public unsafe HashSet<ParseObject> uniqueObjects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr_uniqueObjects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ParseObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr_uniqueObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x00015A04 File Offset: 0x00013C04
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x00015A36 File Offset: 0x00013C36
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x060003CA RID: 970 RVA: 0x00015A6C File Offset: 0x00013C6C
			// (set) Token: 0x060003CB RID: 971 RVA: 0x00015AA0 File Offset: 0x00013CA0
			public unsafe Func<Task, Object> __9__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr___9__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_0<T>.NativeFieldInfoPtr___9__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002C1 RID: 705
			private static readonly IntPtr NativeFieldInfoPtr_uniqueObjects;

			// Token: 0x040002C2 RID: 706
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040002C3 RID: 707
			private static readonly IntPtr NativeFieldInfoPtr___9__3;

			// Token: 0x040002C4 RID: 708
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002C5 RID: 709
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAllAsync_b__0_Internal_Task_1_Object_Task_0;

			// Token: 0x040002C6 RID: 710
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAllAsync_b__3_Internal_Object_Task_0;
		}

		// Token: 0x02000051 RID: 81
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass68_1`1")]
		public sealed class __c__DisplayClass68_1<T> : Object where T : ParseObject
		{
			// Token: 0x060003CC RID: 972 RVA: 0x00015AC8 File Offset: 0x00013CC8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass68_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass68_1<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CD RID: 973 RVA: 0x00015B14 File Offset: 0x00013D14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011410, XrefRangeEnd = 1011427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _DeleteAllAsync_b__2(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass68_1<T>.NativeMethodInfoPtr__DeleteAllAsync_b__2_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060003CE RID: 974 RVA: 0x00015B84 File Offset: 0x00013D84
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass68_1()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass68_1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass68_1<T>.NativeFieldInfoPtr_states = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr, "states");
				ParseObject.__c__DisplayClass68_1<T>.NativeFieldInfoPtr_field_Public___c__DisplayClass68_0_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr, "CS$<>8__locals1");
				ParseObject.__c__DisplayClass68_1<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr, 100663767);
				ParseObject.__c__DisplayClass68_1<T>.NativeMethodInfoPtr__DeleteAllAsync_b__2_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass68_1<T>>.NativeClassPtr, 100663768);
			}

			// Token: 0x060003CF RID: 975 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass68_1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x060003D0 RID: 976 RVA: 0x00015C3C File Offset: 0x00013E3C
			// (set) Token: 0x060003D1 RID: 977 RVA: 0x00015C70 File Offset: 0x00013E70
			public unsafe List<IObjectState> states
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_1<T>.NativeFieldInfoPtr_states);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IObjectState>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_1<T>.NativeFieldInfoPtr_states), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x060003D2 RID: 978 RVA: 0x00015C98 File Offset: 0x00013E98
			// (set) Token: 0x060003D3 RID: 979 RVA: 0x00015CCC File Offset: 0x00013ECC
			public unsafe ParseObject.__c__DisplayClass68_0<T> field_Public___c__DisplayClass68_0_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_1<T>.NativeFieldInfoPtr_field_Public___c__DisplayClass68_0_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.__c__DisplayClass68_0<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass68_1<T>.NativeFieldInfoPtr_field_Public___c__DisplayClass68_0_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002C7 RID: 711
			private static readonly IntPtr NativeFieldInfoPtr_states;

			// Token: 0x040002C8 RID: 712
			private static readonly IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass68_0_1_T_0;

			// Token: 0x040002C9 RID: 713
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002CA RID: 714
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAllAsync_b__2_Internal_Task_Task_0;
		}

		// Token: 0x02000052 RID: 82
		[ObfuscatedName("Parse.ParseObject/<>c__68`1")]
		[Serializable]
		public sealed class __c__68<T> : Object where T : ParseObject
		{
			// Token: 0x060003D4 RID: 980 RVA: 0x00015CF4 File Offset: 0x00013EF4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__68()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__68<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003D5 RID: 981 RVA: 0x00015D40 File Offset: 0x00013F40
			[CallerCount(0)]
			public unsafe IObjectState _DeleteAllAsync_b__68_1(ParseObject t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__68<T>.NativeMethodInfoPtr__DeleteAllAsync_b__68_1_Internal_IObjectState_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x060003D6 RID: 982 RVA: 0x00015DB0 File Offset: 0x00013FB0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__68()
			{
				Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__68`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr);
				ParseObject.__c__68<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr, "<>9");
				ParseObject.__c__68<T>.NativeFieldInfoPtr___9__68_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr, "<>9__68_1");
				ParseObject.__c__68<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr, 100663770);
				ParseObject.__c__68<T>.NativeMethodInfoPtr__DeleteAllAsync_b__68_1_Internal_IObjectState_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__68<T>>.NativeClassPtr, 100663771);
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x00002409 File Offset: 0x00000609
			public __c__68(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x060003D8 RID: 984 RVA: 0x00015E68 File Offset: 0x00014068
			// (set) Token: 0x060003D9 RID: 985 RVA: 0x00015E93 File Offset: 0x00014093
			public unsafe static ParseObject.__c__68<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__68<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.__c__68<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__68<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x060003DA RID: 986 RVA: 0x00015EA8 File Offset: 0x000140A8
			// (set) Token: 0x060003DB RID: 987 RVA: 0x00015ED3 File Offset: 0x000140D3
			public unsafe static Func<ParseObject, IObjectState> __9__68_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__68<T>.NativeFieldInfoPtr___9__68_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__68<T>.NativeFieldInfoPtr___9__68_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002CB RID: 715
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002CC RID: 716
			private static readonly IntPtr NativeFieldInfoPtr___9__68_1;

			// Token: 0x040002CD RID: 717
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002CE RID: 718
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAllAsync_b__68_1_Internal_IObjectState_ParseObject_0;
		}

		// Token: 0x02000053 RID: 83
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass74_0`1")]
		public sealed class __c__DisplayClass74_0<T> : Object
		{
			// Token: 0x060003DC RID: 988 RVA: 0x00015EE8 File Offset: 0x000140E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass74_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass74_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003DD RID: 989 RVA: 0x00015F34 File Offset: 0x00014134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011427, XrefRangeEnd = 1011431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _EnqueueForAll_b__1(Task task)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass74_0<T>.NativeMethodInfoPtr__EnqueueForAll_b__1_Internal_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003DE RID: 990 RVA: 0x00015F90 File Offset: 0x00014190
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass74_0()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass74_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_0<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass74_0<T>.NativeFieldInfoPtr_readyToStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_0<T>>.NativeClassPtr, "readyToStart");
				ParseObject.__c__DisplayClass74_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_0<T>>.NativeClassPtr, 100663772);
				ParseObject.__c__DisplayClass74_0<T>.NativeMethodInfoPtr__EnqueueForAll_b__1_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_0<T>>.NativeClassPtr, 100663773);
			}

			// Token: 0x060003DF RID: 991 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass74_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x060003E0 RID: 992 RVA: 0x00016034 File Offset: 0x00014234
			// (set) Token: 0x060003E1 RID: 993 RVA: 0x00016068 File Offset: 0x00014268
			public unsafe TaskCompletionSource<Object> readyToStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_0<T>.NativeFieldInfoPtr_readyToStart);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_0<T>.NativeFieldInfoPtr_readyToStart), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002CF RID: 719
			private static readonly IntPtr NativeFieldInfoPtr_readyToStart;

			// Token: 0x040002D0 RID: 720
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002D1 RID: 721
			private static readonly IntPtr NativeMethodInfoPtr__EnqueueForAll_b__1_Internal_Void_Task_0;
		}

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass74_1`1")]
		public sealed class __c__DisplayClass74_1<T> : Object
		{
			// Token: 0x060003E2 RID: 994 RVA: 0x00016090 File Offset: 0x00014290
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass74_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass74_1<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E3 RID: 995 RVA: 0x000160DC File Offset: 0x000142DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011431, XrefRangeEnd = 1011433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<T> _EnqueueForAll_b__2(Task task)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__DisplayClass74_1<T>.NativeMethodInfoPtr__EnqueueForAll_b__2_Internal_Task_1_T_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
				}
			}

			// Token: 0x060003E4 RID: 996 RVA: 0x0001614C File Offset: 0x0001434C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass74_1()
			{
				Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass74_1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr);
				ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr_childTasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr, "childTasks");
				ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr_fullTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr, "fullTask");
				ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr, "<>9__2");
				ParseObject.__c__DisplayClass74_1<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr, 100663774);
				ParseObject.__c__DisplayClass74_1<T>.NativeMethodInfoPtr__EnqueueForAll_b__2_Internal_Task_1_T_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__DisplayClass74_1<T>>.NativeClassPtr, 100663775);
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass74_1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060003E6 RID: 998 RVA: 0x00016218 File Offset: 0x00014418
			// (set) Token: 0x060003E7 RID: 999 RVA: 0x0001624C File Offset: 0x0001444C
			public unsafe List<Task> childTasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr_childTasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr_childTasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00016274 File Offset: 0x00014474
			// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000162A8 File Offset: 0x000144A8
			public unsafe Task<T> fullTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr_fullTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr_fullTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x060003EA RID: 1002 RVA: 0x000162D0 File Offset: 0x000144D0
			// (set) Token: 0x060003EB RID: 1003 RVA: 0x00016304 File Offset: 0x00014504
			public unsafe Func<Task, Task<T>> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task<T>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.__c__DisplayClass74_1<T>.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002D2 RID: 722
			private static readonly IntPtr NativeFieldInfoPtr_childTasks;

			// Token: 0x040002D3 RID: 723
			private static readonly IntPtr NativeFieldInfoPtr_fullTask;

			// Token: 0x040002D4 RID: 724
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x040002D5 RID: 725
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002D6 RID: 726
			private static readonly IntPtr NativeMethodInfoPtr__EnqueueForAll_b__2_Internal_Task_1_T_Task_0;
		}

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("Parse.ParseObject/<>c__74`1")]
		[Serializable]
		public sealed class __c__74<T> : Object
		{
			// Token: 0x060003EC RID: 1004 RVA: 0x0001632C File Offset: 0x0001452C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__74()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__74<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x00016378 File Offset: 0x00014578
			[CallerCount(0)]
			public unsafe Object _EnqueueForAll_b__74_0(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.__c__74<T>.NativeMethodInfoPtr__EnqueueForAll_b__74_0_Internal_Object_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060003EE RID: 1006 RVA: 0x000163E8 File Offset: 0x000145E8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__74()
			{
				Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__74`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr);
				ParseObject.__c__74<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr, "<>9");
				ParseObject.__c__74<T>.NativeFieldInfoPtr___9__74_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr, "<>9__74_0");
				ParseObject.__c__74<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr, 100663777);
				ParseObject.__c__74<T>.NativeMethodInfoPtr__EnqueueForAll_b__74_0_Internal_Object_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.__c__74<T>>.NativeClassPtr, 100663778);
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x00002409 File Offset: 0x00000609
			public __c__74(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000164A0 File Offset: 0x000146A0
			// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000164CB File Offset: 0x000146CB
			public unsafe static ParseObject.__c__74<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__74<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject.__c__74<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__74<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000164E0 File Offset: 0x000146E0
			// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0001650B File Offset: 0x0001470B
			public unsafe static Func<ParseObject, Object> __9__74_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObject.__c__74<T>.NativeFieldInfoPtr___9__74_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObject.__c__74<T>.NativeFieldInfoPtr___9__74_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002D7 RID: 727
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002D8 RID: 728
			private static readonly IntPtr NativeFieldInfoPtr___9__74_0;

			// Token: 0x040002D9 RID: 729
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002DA RID: 730
			private static readonly IntPtr NativeMethodInfoPtr__EnqueueForAll_b__74_0_Internal_Object_ParseObject_0;
		}

		// Token: 0x02000056 RID: 86
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass113_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBovaUnique : Object
		{
			// Token: 0x060003F4 RID: 1012 RVA: 0x00016520 File Offset: 0x00014720
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBovaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x0001656C File Offset: 0x0001476C
			[CallerCount(0)]
			public unsafe void _set_IsNew_b__0(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeMethodInfoPtr__set_IsNew_b__0_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003F6 RID: 1014 RVA: 0x000165C8 File Offset: 0x000147C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBovaUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass113_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique>.NativeClassPtr, "value");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique>.NativeClassPtr, 100663779);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeMethodInfoPtr__set_IsNew_b__0_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique>.NativeClassPtr, 100663780);
			}

			// Token: 0x060003F7 RID: 1015 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedBovaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00016630 File Offset: 0x00014830
			// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00016658 File Offset: 0x00014858
			public unsafe bool value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeFieldInfoPtr_value);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedBovaUnique.NativeFieldInfoPtr_value)) = value;
				}
			}

			// Token: 0x040002DB RID: 731
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040002DC RID: 732
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002DD RID: 733
			private static readonly IntPtr NativeMethodInfoPtr__set_IsNew_b__0_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("Parse.ParseObject/<>c__DisplayClass126_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStobUnique : Object
		{
			// Token: 0x060003FA RID: 1018 RVA: 0x0001667C File Offset: 0x0001487C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStobUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003FB RID: 1019 RVA: 0x000166C8 File Offset: 0x000148C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1011433, XrefRangeEnd = 1011435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SetObjectIdInternal_b__0(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeMethodInfoPtr__SetObjectIdInternal_b__0_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003FC RID: 1020 RVA: 0x00016724 File Offset: 0x00014924
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStobUnique()
			{
				Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObject>.NativeClassPtr, "<>c__DisplayClass126_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique>.NativeClassPtr);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeFieldInfoPtr_objectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique>.NativeClassPtr, "objectId");
				ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique>.NativeClassPtr, 100663781);
				ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeMethodInfoPtr__SetObjectIdInternal_b__0_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique>.NativeClassPtr, 100663782);
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStobUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x060003FE RID: 1022 RVA: 0x0001678C File Offset: 0x0001498C
			// (set) Token: 0x060003FF RID: 1023 RVA: 0x000167B5 File Offset: 0x000149B5
			public unsafe string objectId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeFieldInfoPtr_objectId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObject.ObjectCompilerGeneratedNPrivateSealedStobUnique.NativeFieldInfoPtr_objectId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040002DE RID: 734
			private static readonly IntPtr NativeFieldInfoPtr_objectId;

			// Token: 0x040002DF RID: 735
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002E0 RID: 736
			private static readonly IntPtr NativeMethodInfoPtr__SetObjectIdInternal_b__0_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x02000058 RID: 88
		private sealed class MethodInfoStoreGeneric_Create_Public_Static_T_0<T>
		{
			// Token: 0x040002E1 RID: 737
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_Create_Public_Static_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000059 RID: 89
		private sealed class MethodInfoStoreGeneric_CreateWithoutData_Public_Static_T_String_0<T>
		{
			// Token: 0x040002E2 RID: 738
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_CreateWithoutData_Public_Static_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005A RID: 90
		private sealed class MethodInfoStoreGeneric_FromState_Internal_Static_T_IObjectState_String_0<T>
		{
			// Token: 0x040002E3 RID: 739
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_FromState_Internal_Static_T_IObjectState_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005B RID: 91
		private sealed class MethodInfoStoreGeneric_SetProperty_Protected_Void_T_String_0<T>
		{
			// Token: 0x040002E4 RID: 740
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_SetProperty_Protected_Void_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005C RID: 92
		private sealed class MethodInfoStoreGeneric_GetRelationProperty_Protected_ParseRelation_1_T_String_0<T>
		{
			// Token: 0x040002E5 RID: 741
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_GetRelationProperty_Protected_ParseRelation_1_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005D RID: 93
		private sealed class MethodInfoStoreGeneric_GetProperty_Protected_T_String_0<T>
		{
			// Token: 0x040002E6 RID: 742
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_GetProperty_Protected_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005E RID: 94
		private sealed class MethodInfoStoreGeneric_GetProperty_Protected_T_T_String_0<T>
		{
			// Token: 0x040002E7 RID: 743
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_GetProperty_Protected_T_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005F RID: 95
		private sealed class MethodInfoStoreGeneric_RegisterSubclass_Public_Static_Void_0<T>
		{
			// Token: 0x040002E8 RID: 744
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_RegisterSubclass_Public_Static_Void_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000060 RID: 96
		private sealed class MethodInfoStoreGeneric_UnregisterSubclass_Internal_Static_Void_0<T>
		{
			// Token: 0x040002E9 RID: 745
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_UnregisterSubclass_Internal_Static_Void_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000061 RID: 97
		private sealed class MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002EA RID: 746
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000062 RID: 98
		private sealed class MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x040002EB RID: 747
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000063 RID: 99
		private sealed class MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002EC RID: 748
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000064 RID: 100
		private sealed class MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x040002ED RID: 749
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000065 RID: 101
		private sealed class MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002EE RID: 750
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000066 RID: 102
		private sealed class MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x040002EF RID: 751
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000067 RID: 103
		private sealed class MethodInfoStoreGeneric_FetchAllInternalAsync_Private_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_Boolean_Task_CancellationToken_0<T>
		{
			// Token: 0x040002F0 RID: 752
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_FetchAllInternalAsync_Private_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_Boolean_Task_CancellationToken_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000068 RID: 104
		private sealed class MethodInfoStoreGeneric_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002F1 RID: 753
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000069 RID: 105
		private sealed class MethodInfoStoreGeneric_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x040002F2 RID: 754
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_DeleteAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006A RID: 106
		private sealed class MethodInfoStoreGeneric_EnqueueForAll_Private_Static_Task_1_T_IEnumerable_1_ParseObject_Func_2_Task_Task_1_T_CancellationToken_0<T>
		{
			// Token: 0x040002F3 RID: 755
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_EnqueueForAll_Private_Static_Task_1_T_IEnumerable_1_ParseObject_Func_2_Task_Task_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006B RID: 107
		private sealed class MethodInfoStoreGeneric_SetIfDifferent_Internal_Void_String_T_0<T>
		{
			// Token: 0x040002F4 RID: 756
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_SetIfDifferent_Internal_Void_String_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006C RID: 108
		private sealed class MethodInfoStoreGeneric_AddRangeToList_Public_Void_String_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002F5 RID: 757
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_AddRangeToList_Public_Void_String_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006D RID: 109
		private sealed class MethodInfoStoreGeneric_AddRangeUniqueToList_Public_Void_String_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002F6 RID: 758
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_AddRangeUniqueToList_Public_Void_String_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006E RID: 110
		private sealed class MethodInfoStoreGeneric_RemoveAllFromList_Public_Void_String_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002F7 RID: 759
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_RemoveAllFromList_Public_Void_String_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006F RID: 111
		private sealed class MethodInfoStoreGeneric_Get_Public_T_String_0<T>
		{
			// Token: 0x040002F8 RID: 760
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_Get_Public_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000070 RID: 112
		private sealed class MethodInfoStoreGeneric_GetRelation_Public_ParseRelation_1_T_String_0<T>
		{
			// Token: 0x040002F9 RID: 761
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_GetRelation_Public_ParseRelation_1_T_String_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000071 RID: 113
		private sealed class MethodInfoStoreGeneric_TryGetValue_Public_Boolean_String_byref_T_0<T>
		{
			// Token: 0x040002FA RID: 762
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObject.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_T_0, Il2CppClassPointerStore<ParseObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
