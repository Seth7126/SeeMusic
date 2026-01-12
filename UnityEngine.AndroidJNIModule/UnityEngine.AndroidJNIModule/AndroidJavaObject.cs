using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	public class AndroidJavaObject : Object
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00002CD8 File Offset: 0x00000ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147964, XrefRangeEnd = 1147975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject(string className, Il2CppStringArray args)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002D54 File Offset: 0x00000F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147975, XrefRangeEnd = 1147986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject(string className, Il2CppReferenceArray<AndroidJavaObject> args)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002DD0 File Offset: 0x00000FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147986, XrefRangeEnd = 1147997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject(string className, Il2CppReferenceArray<AndroidJavaClass> args)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002E4C File Offset: 0x0000104C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147997, XrefRangeEnd = 1148008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject(string className, Il2CppReferenceArray<AndroidJavaProxy> args)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002EC8 File Offset: 0x000010C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148008, XrefRangeEnd = 1148019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject(string className, Il2CppReferenceArray<AndroidJavaRunnable> args)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaRunnable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F44 File Offset: 0x00001144
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1148021, RefRangeEnd = 1148023, XrefRangeStart = 1148019, XrefRangeEnd = 1148021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject(string className, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002FD4 File Offset: 0x000011D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1148027, RefRangeEnd = 1148029, XrefRangeStart = 1148023, XrefRangeEnd = 1148027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003018 File Offset: 0x00001218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148029, XrefRangeEnd = 1148039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Call<T>(string methodName, Il2CppArrayBase<T> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_Call_Public_Void_String_Il2CppArrayBase_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000308C File Offset: 0x0000128C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1148040, RefRangeEnd = 1148049, XrefRangeStart = 1148039, XrefRangeEnd = 1148040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Call(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_Call_Public_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003114 File Offset: 0x00001314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148049, XrefRangeEnd = 1148059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CallStatic<T>(string methodName, Il2CppArrayBase<T> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_CallStatic_Public_Void_String_Il2CppArrayBase_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003188 File Offset: 0x00001388
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1148060, RefRangeEnd = 1148066, XrefRangeStart = 1148059, XrefRangeEnd = 1148060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CallStatic(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003210 File Offset: 0x00001410
		[CallerCount(54)]
		[CachedScanResults(RefRangeStart = 1148066, RefRangeEnd = 1148120, XrefRangeStart = 1148066, XrefRangeEnd = 1148066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldType Get<FieldType>(string fieldName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_Get_Public_FieldType_String_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<FieldType>(intPtr, false, true);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003274 File Offset: 0x00001474
		[CallerCount(0)]
		public unsafe void Set<FieldType>(string fieldName, FieldType val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(FieldType).IsValueType)
			{
				FieldType fieldType = val;
				intPtr = ((fieldType is string) ? IL2CPP.ManagedStringToIl2Cpp(fieldType as string) : IL2CPP.Il2CppObjectBaseToPtr(fieldType as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref val;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_Set_Public_Void_String_FieldType_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003324 File Offset: 0x00001524
		[CallerCount(54)]
		[CachedScanResults(RefRangeStart = 1148066, RefRangeEnd = 1148120, XrefRangeStart = 1148066, XrefRangeEnd = 1148120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldType GetStatic<FieldType>(string fieldName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_GetStatic_Public_FieldType_String_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<FieldType>(intPtr, false, true);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003388 File Offset: 0x00001588
		[CallerCount(0)]
		public unsafe void SetStatic<FieldType>(string fieldName, FieldType val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(FieldType).IsValueType)
			{
				FieldType fieldType = val;
				intPtr = ((fieldType is string) ? IL2CPP.ManagedStringToIl2Cpp(fieldType as string) : IL2CPP.Il2CppObjectBaseToPtr(fieldType as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref val;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_SetStatic_Public_Void_String_FieldType_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003438 File Offset: 0x00001638
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1148122, RefRangeEnd = 1148136, XrefRangeStart = 1148120, XrefRangeEnd = 1148122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetRawObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_GetRawObject_Public_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003488 File Offset: 0x00001688
		[CallerCount(0)]
		public unsafe IntPtr GetRawClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_GetRawClass_Public_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000034D8 File Offset: 0x000016D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148136, XrefRangeEnd = 1148154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject CloneReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_CloneReference_Public_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003530 File Offset: 0x00001730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148154, XrefRangeEnd = 1148163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReturnType Call<ReturnType, T>(string methodName, Il2CppArrayBase<T> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_Call_Public_ReturnType_String_Il2CppArrayBase_1_T_0<ReturnType, T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<ReturnType>(intPtr, false, true);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000035AC File Offset: 0x000017AC
		[CallerCount(169)]
		[CachedScanResults(RefRangeStart = 1148163, RefRangeEnd = 1148332, XrefRangeStart = 1148163, XrefRangeEnd = 1148163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe !!0 Call(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_Call_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0<!!0>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<!!0>(intPtr, false, true);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003640 File Offset: 0x00001840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148332, XrefRangeEnd = 1148341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReturnType CallStatic<ReturnType, T>(string methodName, Il2CppArrayBase<T> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_CallStatic_Public_ReturnType_String_Il2CppArrayBase_1_T_0<ReturnType, T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<ReturnType>(intPtr, false, true);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000036BC File Offset: 0x000018BC
		[CallerCount(169)]
		[CachedScanResults(RefRangeStart = 1148163, RefRangeEnd = 1148332, XrefRangeStart = 1148163, XrefRangeEnd = 1148332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe !!0 CallStatic(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_CallStatic_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0<!!0>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<!!0>(intPtr, false, true);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003750 File Offset: 0x00001950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148341, XrefRangeEnd = 1148347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugPrint(string msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_DebugPrint_Protected_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000037AC File Offset: 0x000019AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148347, XrefRangeEnd = 1148393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugPrint(string call, string methodName, string signature, Il2CppReferenceArray<Object> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(call);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_DebugPrint_Protected_Void_String_String_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003850 File Offset: 0x00001A50
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1148425, RefRangeEnd = 1148431, XrefRangeStart = 1148393, XrefRangeEnd = 1148425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _AndroidJavaObject(string className, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__AndroidJavaObject_Private_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000038D8 File Offset: 0x00001AD8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003924 File Offset: 0x00001B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148431, XrefRangeEnd = 1148434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AndroidJavaObject.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003974 File Offset: 0x00001B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148434, XrefRangeEnd = 1148438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AndroidJavaObject.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000039D4 File Offset: 0x00001BD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1148448, RefRangeEnd = 1148450, XrefRangeStart = 1148438, XrefRangeEnd = 1148448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Call(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__Call_Protected_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003A5C File Offset: 0x00001C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148450, XrefRangeEnd = 1148664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe !!0 _Call(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric__Call_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0<!!0>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<!!0>(intPtr, false, true);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003AF0 File Offset: 0x00001CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148664, XrefRangeEnd = 1148723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldType _Get<FieldType>(string fieldName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric__Get_Protected_FieldType_String_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<FieldType>(intPtr, false, true);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003B54 File Offset: 0x00001D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148723, XrefRangeEnd = 1148798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Set<FieldType>(string fieldName, FieldType val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(FieldType).IsValueType)
			{
				FieldType fieldType = val;
				intPtr = ((fieldType is string) ? IL2CPP.ManagedStringToIl2Cpp(fieldType as string) : IL2CPP.Il2CppObjectBaseToPtr(fieldType as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref val;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric__Set_Protected_Void_String_FieldType_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003C04 File Offset: 0x00001E04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1148808, RefRangeEnd = 1148810, XrefRangeStart = 1148798, XrefRangeEnd = 1148808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _CallStatic(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__CallStatic_Protected_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003C8C File Offset: 0x00001E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1148810, XrefRangeEnd = 1149022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe !!0 _CallStatic(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric__CallStatic_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0<!!0>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<!!0>(intPtr, false, true);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003D20 File Offset: 0x00001F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149022, XrefRangeEnd = 1149081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldType _GetStatic<FieldType>(string fieldName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric__GetStatic_Protected_FieldType_String_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<FieldType>(intPtr, false, true);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003D84 File Offset: 0x00001F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149081, XrefRangeEnd = 1149156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _SetStatic<FieldType>(string fieldName, FieldType val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(FieldType).IsValueType)
			{
				FieldType fieldType = val;
				intPtr = ((fieldType is string) ? IL2CPP.ManagedStringToIl2Cpp(fieldType as string) : IL2CPP.Il2CppObjectBaseToPtr(fieldType as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref val;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric__SetStatic_Protected_Void_String_FieldType_0<FieldType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003E34 File Offset: 0x00002034
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1149163, RefRangeEnd = 1149166, XrefRangeStart = 1149156, XrefRangeEnd = 1149163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref jobject;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_AndroidJavaObjectDeleteLocalRef_Internal_Static_AndroidJavaObject_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003E90 File Offset: 0x00002090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1149173, RefRangeEnd = 1149175, XrefRangeStart = 1149166, XrefRangeEnd = 1149173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref jclass;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr_AndroidJavaClassDeleteLocalRef_Internal_Static_AndroidJavaClass_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003EEC File Offset: 0x000020EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149175, XrefRangeEnd = 1149185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReturnType FromJavaArrayDeleteLocalRef<ReturnType>(IntPtr jobject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref jobject;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.MethodInfoStoreGeneric_FromJavaArrayDeleteLocalRef_Internal_Static_ReturnType_IntPtr_0<ReturnType>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<ReturnType>(intPtr, false, true);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003F3C File Offset: 0x0000213C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1148122, RefRangeEnd = 1148136, XrefRangeStart = 1148122, XrefRangeEnd = 1148136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr _GetRawObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__GetRawObject_Protected_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003F8C File Offset: 0x0000218C
		[CallerCount(0)]
		public unsafe IntPtr _GetRawClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObject.NativeMethodInfoPtr__GetRawClass_Protected_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003FDC File Offset: 0x000021DC
		public AndroidJavaObject(string className, params Object[] args)
			: this(className, new Il2CppReferenceArray<Object>(args))
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003FF1 File Offset: 0x000021F1
		public void Call(string methodName, params Object[] args)
		{
			this.Call(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004006 File Offset: 0x00002206
		public void CallStatic(string methodName, params Object[] args)
		{
			this.CallStatic(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000401B File Offset: 0x0000221B
		public ReturnType Call<ReturnType, ReturnType>(string methodName, params Object[] args)
		{
			return this.Call(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004030 File Offset: 0x00002230
		public ReturnType CallStatic<ReturnType, ReturnType>(string methodName, params Object[] args)
		{
			return this.CallStatic(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004045 File Offset: 0x00002245
		public void _AndroidJavaObject(string className, params Object[] args)
		{
			this._AndroidJavaObject(className, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000405A File Offset: 0x0000225A
		public void _Call(string methodName, params Object[] args)
		{
			this._Call(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000406F File Offset: 0x0000226F
		public ReturnType _Call<ReturnType, ReturnType>(string methodName, params Object[] args)
		{
			return this._Call(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004084 File Offset: 0x00002284
		public void _CallStatic(string methodName, params Object[] args)
		{
			this._CallStatic(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004099 File Offset: 0x00002299
		public ReturnType _CallStatic<ReturnType, ReturnType>(string methodName, params Object[] args)
		{
			return this._CallStatic(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000040B0 File Offset: 0x000022B0
		// Note: this type is marked as 'beforefieldinit'.
		static AndroidJavaObject()
		{
			Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine", "AndroidJavaObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr);
			AndroidJavaObject.NativeFieldInfoPtr_enableDebugPrints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, "enableDebugPrints");
			AndroidJavaObject.NativeFieldInfoPtr_m_jobject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, "m_jobject");
			AndroidJavaObject.NativeFieldInfoPtr_m_jclass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, "m_jclass");
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663317);
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663318);
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663319);
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663320);
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaRunnable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663321);
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663322);
			AndroidJavaObject.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663323);
			AndroidJavaObject.NativeMethodInfoPtr_Call_Public_Void_String_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663324);
			AndroidJavaObject.NativeMethodInfoPtr_Call_Public_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663325);
			AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_Void_String_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663326);
			AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663327);
			AndroidJavaObject.NativeMethodInfoPtr_Get_Public_FieldType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663328);
			AndroidJavaObject.NativeMethodInfoPtr_Set_Public_Void_String_FieldType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663329);
			AndroidJavaObject.NativeMethodInfoPtr_GetStatic_Public_FieldType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663330);
			AndroidJavaObject.NativeMethodInfoPtr_SetStatic_Public_Void_String_FieldType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663331);
			AndroidJavaObject.NativeMethodInfoPtr_GetRawObject_Public_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663332);
			AndroidJavaObject.NativeMethodInfoPtr_GetRawClass_Public_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663333);
			AndroidJavaObject.NativeMethodInfoPtr_CloneReference_Public_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663334);
			AndroidJavaObject.NativeMethodInfoPtr_Call_Public_ReturnType_String_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663335);
			AndroidJavaObject.NativeMethodInfoPtr_Call_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663336);
			AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_ReturnType_String_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663337);
			AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663338);
			AndroidJavaObject.NativeMethodInfoPtr_DebugPrint_Protected_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663339);
			AndroidJavaObject.NativeMethodInfoPtr_DebugPrint_Protected_Void_String_String_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663340);
			AndroidJavaObject.NativeMethodInfoPtr__AndroidJavaObject_Private_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663341);
			AndroidJavaObject.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663343);
			AndroidJavaObject.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663344);
			AndroidJavaObject.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663345);
			AndroidJavaObject.NativeMethodInfoPtr__Call_Protected_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663346);
			AndroidJavaObject.NativeMethodInfoPtr__Call_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663347);
			AndroidJavaObject.NativeMethodInfoPtr__Get_Protected_FieldType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663348);
			AndroidJavaObject.NativeMethodInfoPtr__Set_Protected_Void_String_FieldType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663349);
			AndroidJavaObject.NativeMethodInfoPtr__CallStatic_Protected_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663350);
			AndroidJavaObject.NativeMethodInfoPtr__CallStatic_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663351);
			AndroidJavaObject.NativeMethodInfoPtr__GetStatic_Protected_FieldType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663352);
			AndroidJavaObject.NativeMethodInfoPtr__SetStatic_Protected_Void_String_FieldType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663353);
			AndroidJavaObject.NativeMethodInfoPtr_AndroidJavaObjectDeleteLocalRef_Internal_Static_AndroidJavaObject_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663354);
			AndroidJavaObject.NativeMethodInfoPtr_AndroidJavaClassDeleteLocalRef_Internal_Static_AndroidJavaClass_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663355);
			AndroidJavaObject.NativeMethodInfoPtr_FromJavaArrayDeleteLocalRef_Internal_Static_ReturnType_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663356);
			AndroidJavaObject.NativeMethodInfoPtr__GetRawObject_Protected_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663357);
			AndroidJavaObject.NativeMethodInfoPtr__GetRawClass_Protected_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr, 100663358);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000249C File Offset: 0x0000069C
		public AndroidJavaObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00004450 File Offset: 0x00002650
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000446E File Offset: 0x0000266E
		public unsafe static bool enableDebugPrints
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(AndroidJavaObject.NativeFieldInfoPtr_enableDebugPrints, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidJavaObject.NativeFieldInfoPtr_enableDebugPrints, (void*)(&value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004480 File Offset: 0x00002680
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000044B4 File Offset: 0x000026B4
		public unsafe GlobalJavaObjectRef m_jobject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObject.NativeFieldInfoPtr_m_jobject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GlobalJavaObjectRef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObject.NativeFieldInfoPtr_m_jobject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000044DC File Offset: 0x000026DC
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00004510 File Offset: 0x00002710
		public unsafe GlobalJavaObjectRef m_jclass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObject.NativeFieldInfoPtr_m_jclass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GlobalJavaObjectRef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObject.NativeFieldInfoPtr_m_jclass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_enableDebugPrints;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_m_jobject;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_m_jclass;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaObject_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaClass_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaProxy_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_AndroidJavaRunnable_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Void_String_Il2CppArrayBase_1_T_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_CallStatic_Public_Void_String_Il2CppArrayBase_1_T_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_CallStatic_Public_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_FieldType_String_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_String_FieldType_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_GetStatic_Public_FieldType_String_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_SetStatic_Public_Void_String_FieldType_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_GetRawObject_Public_IntPtr_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_GetRawClass_Public_IntPtr_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_CloneReference_Public_AndroidJavaObject_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_ReturnType_String_Il2CppArrayBase_1_T_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_CallStatic_Public_ReturnType_String_Il2CppArrayBase_1_T_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_CallStatic_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_DebugPrint_Protected_Void_String_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_DebugPrint_Protected_Void_String_String_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr__AndroidJavaObject_Private_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr__Call_Protected_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr__Call_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr__Get_Protected_FieldType_String_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr__Set_Protected_Void_String_FieldType_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr__CallStatic_Protected_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr__CallStatic_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr__GetStatic_Protected_FieldType_String_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr__SetStatic_Protected_Void_String_FieldType_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_AndroidJavaObjectDeleteLocalRef_Internal_Static_AndroidJavaObject_IntPtr_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_AndroidJavaClassDeleteLocalRef_Internal_Static_AndroidJavaClass_IntPtr_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_FromJavaArrayDeleteLocalRef_Internal_Static_ReturnType_IntPtr_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr__GetRawObject_Protected_IntPtr_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr__GetRawClass_Protected_IntPtr_0;

		// Token: 0x02000008 RID: 8
		private sealed class MethodInfoStoreGeneric_Call_Public_Void_String_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000047 RID: 71
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_Call_Public_Void_String_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000009 RID: 9
		private sealed class MethodInfoStoreGeneric_CallStatic_Public_Void_String_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000048 RID: 72
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_Void_String_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000A RID: 10
		private sealed class MethodInfoStoreGeneric_Get_Public_FieldType_String_0<FieldType>
		{
			// Token: 0x04000049 RID: 73
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_Get_Public_FieldType_String_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000B RID: 11
		private sealed class MethodInfoStoreGeneric_Set_Public_Void_String_FieldType_0<FieldType>
		{
			// Token: 0x0400004A RID: 74
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_Set_Public_Void_String_FieldType_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000C RID: 12
		private sealed class MethodInfoStoreGeneric_GetStatic_Public_FieldType_String_0<FieldType>
		{
			// Token: 0x0400004B RID: 75
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_GetStatic_Public_FieldType_String_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000D RID: 13
		private sealed class MethodInfoStoreGeneric_SetStatic_Public_Void_String_FieldType_0<FieldType>
		{
			// Token: 0x0400004C RID: 76
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_SetStatic_Public_Void_String_FieldType_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000E RID: 14
		private sealed class MethodInfoStoreGeneric_Call_Public_ReturnType_String_Il2CppArrayBase_1_T_0<ReturnType, T>
		{
			// Token: 0x0400004D RID: 77
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_Call_Public_ReturnType_String_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200000F RID: 15
		private sealed class MethodInfoStoreGeneric_Call_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0<ReturnType>
		{
			// Token: 0x0400004E RID: 78
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_Call_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000010 RID: 16
		private sealed class MethodInfoStoreGeneric_CallStatic_Public_ReturnType_String_Il2CppArrayBase_1_T_0<ReturnType, T>
		{
			// Token: 0x0400004F RID: 79
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_ReturnType_String_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000011 RID: 17
		private sealed class MethodInfoStoreGeneric_CallStatic_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0<ReturnType>
		{
			// Token: 0x04000050 RID: 80
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_CallStatic_Public_ReturnType_String_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000012 RID: 18
		private sealed class MethodInfoStoreGeneric__Call_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0<ReturnType>
		{
			// Token: 0x04000051 RID: 81
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr__Call_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000013 RID: 19
		private sealed class MethodInfoStoreGeneric__Get_Protected_FieldType_String_0<FieldType>
		{
			// Token: 0x04000052 RID: 82
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr__Get_Protected_FieldType_String_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000014 RID: 20
		private sealed class MethodInfoStoreGeneric__Set_Protected_Void_String_FieldType_0<FieldType>
		{
			// Token: 0x04000053 RID: 83
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr__Set_Protected_Void_String_FieldType_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000015 RID: 21
		private sealed class MethodInfoStoreGeneric__CallStatic_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0<ReturnType>
		{
			// Token: 0x04000054 RID: 84
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr__CallStatic_Protected_ReturnType_String_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000016 RID: 22
		private sealed class MethodInfoStoreGeneric__GetStatic_Protected_FieldType_String_0<FieldType>
		{
			// Token: 0x04000055 RID: 85
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr__GetStatic_Protected_FieldType_String_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000017 RID: 23
		private sealed class MethodInfoStoreGeneric__SetStatic_Protected_Void_String_FieldType_0<FieldType>
		{
			// Token: 0x04000056 RID: 86
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr__SetStatic_Protected_Void_String_FieldType_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<FieldType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_FromJavaArrayDeleteLocalRef_Internal_Static_ReturnType_IntPtr_0<ReturnType>
		{
			// Token: 0x04000057 RID: 87
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObject.NativeMethodInfoPtr_FromJavaArrayDeleteLocalRef_Internal_Static_ReturnType_IntPtr_0, Il2CppClassPointerStore<AndroidJavaObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}
	}
}
