using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x02000056 RID: 86
	public static class EnumCompiledCache<T> : Object where T : new()
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00010120 File Offset: 0x0000E320
		[CallerCount(0)]
		public unsafe static Func<T, Y> GenerateConvertTo<Y>() where Y : new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<Y>.MethodInfoStoreGeneric_GenerateConvertTo_Private_Static_Func_2_T_Y_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, Y>>(intPtr3) : null;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00010168 File Offset: 0x0000E368
		[CallerCount(0)]
		public unsafe static Func<Y, T> GenerateConvertFrom<Y>() where Y : new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<Y>.MethodInfoStoreGeneric_GenerateConvertFrom_Private_Static_Func_2_Y_T_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Y, T>>(intPtr3) : null;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000101B0 File Offset: 0x0000E3B0
		[CallerCount(0)]
		public unsafe static Func<Y, bool> GenerateIsDefined<Y>() where Y : new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<Y>.MethodInfoStoreGeneric_GenerateIsDefined_Private_Static_Func_2_Y_Boolean_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Y, bool>>(intPtr3) : null;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000101F8 File Offset: 0x0000E3F8
		[CallerCount(0)]
		public unsafe static Func<T, T, bool> GenerateHasFlag()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateHasFlag_Private_Static_Func_3_T_T_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, bool>>(intPtr3) : null;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00010240 File Offset: 0x0000E440
		[CallerCount(0)]
		public unsafe static Func<T, T, T> BitwiseOperator(ExpressionType expressionType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expressionType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_BitwiseOperator_Private_Static_Func_3_T_T_T_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0001029C File Offset: 0x0000E49C
		[CallerCount(0)]
		public unsafe static Func<T, T> BitwiseUnaryOperator(ExpressionType expressionType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expressionType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_BitwiseUnaryOperator_Private_Static_Func_2_T_T_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000102F8 File Offset: 0x0000E4F8
		[CallerCount(0)]
		public unsafe static Func<T, T, T> GenerateUnsetFlag()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateUnsetFlag_Private_Static_Func_3_T_T_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr3) : null;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00010340 File Offset: 0x0000E540
		[CallerCount(0)]
		public unsafe static Func<T, T, T> GenerateBitwiseOr()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseOr_Private_Static_Func_3_T_T_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr3) : null;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00010388 File Offset: 0x0000E588
		[CallerCount(0)]
		public unsafe static Func<T, T, T> GenerateBitwiseAnd()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseAnd_Private_Static_Func_3_T_T_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr3) : null;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000103D0 File Offset: 0x0000E5D0
		[CallerCount(0)]
		public unsafe static Func<T, T, T> GenerateBitwiseExclusiveOr()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseExclusiveOr_Private_Static_Func_3_T_T_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr3) : null;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00010418 File Offset: 0x0000E618
		[CallerCount(0)]
		public unsafe static Func<T, T> GenerateBitwiseNot()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseNot_Private_Static_Func_2_T_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T>>(intPtr3) : null;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00010460 File Offset: 0x0000E660
		// Note: this type is marked as 'beforefieldinit'.
		static EnumCompiledCache()
		{
			Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "EnumCompiledCache`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr);
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedSByte");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedByte");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedUInt16");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedInt16");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedUInt32");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedInt32");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedUInt64");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedInt64");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedSingle");
			EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "IsDefinedDouble");
			EnumCompiledCache<T>.NativeFieldInfoPtr_UnsetFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "UnsetFlag");
			EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseOr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "BitwiseOr");
			EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseAnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "BitwiseAnd");
			EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseExclusiveOr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "BitwiseExclusiveOr");
			EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseNot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "BitwiseNot");
			EnumCompiledCache<T>.NativeFieldInfoPtr_HasFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "HasFlag");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToUInt64");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToInt64");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToUInt32");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToInt32");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToUInt16");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToInt16");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToByte");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToSByte");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToSingle");
			EnumCompiledCache<T>.NativeFieldInfoPtr_ToDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "ToDouble");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromUInt64");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromInt64");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromUInt32");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromInt32");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromUInt16");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromInt16");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromByte");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromSByte");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromSingle");
			EnumCompiledCache<T>.NativeFieldInfoPtr_FromDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "FromDouble");
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateConvertTo_Private_Static_Func_2_T_Y_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663626);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateConvertFrom_Private_Static_Func_2_Y_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663627);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateIsDefined_Private_Static_Func_2_Y_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663628);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateHasFlag_Private_Static_Func_3_T_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663629);
			EnumCompiledCache<T>.NativeMethodInfoPtr_BitwiseOperator_Private_Static_Func_3_T_T_T_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663630);
			EnumCompiledCache<T>.NativeMethodInfoPtr_BitwiseUnaryOperator_Private_Static_Func_2_T_T_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663631);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateUnsetFlag_Private_Static_Func_3_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663632);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseOr_Private_Static_Func_3_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663633);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseAnd_Private_Static_Func_3_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663634);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseExclusiveOr_Private_Static_Func_3_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663635);
			EnumCompiledCache<T>.NativeMethodInfoPtr_GenerateBitwiseNot_Private_Static_Func_2_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, 100663636);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00004557 File Offset: 0x00002757
		public EnumCompiledCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00010878 File Offset: 0x0000EA78
		// (set) Token: 0x0600037E RID: 894 RVA: 0x000108A3 File Offset: 0x0000EAA3
		public unsafe static Func<sbyte, bool> IsDefinedSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<sbyte, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600037F RID: 895 RVA: 0x000108B8 File Offset: 0x0000EAB8
		// (set) Token: 0x06000380 RID: 896 RVA: 0x000108E3 File Offset: 0x0000EAE3
		public unsafe static Func<byte, bool> IsDefinedByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<byte, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000381 RID: 897 RVA: 0x000108F8 File Offset: 0x0000EAF8
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00010923 File Offset: 0x0000EB23
		public unsafe static Func<ushort, bool> IsDefinedUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ushort, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00010938 File Offset: 0x0000EB38
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00010963 File Offset: 0x0000EB63
		public unsafe static Func<short, bool> IsDefinedInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<short, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00010978 File Offset: 0x0000EB78
		// (set) Token: 0x06000386 RID: 902 RVA: 0x000109A3 File Offset: 0x0000EBA3
		public unsafe static Func<uint, bool> IsDefinedUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<uint, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000387 RID: 903 RVA: 0x000109B8 File Offset: 0x0000EBB8
		// (set) Token: 0x06000388 RID: 904 RVA: 0x000109E3 File Offset: 0x0000EBE3
		public unsafe static Func<int, bool> IsDefinedInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000389 RID: 905 RVA: 0x000109F8 File Offset: 0x0000EBF8
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00010A23 File Offset: 0x0000EC23
		public unsafe static Func<ulong, bool> IsDefinedUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ulong, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00010A38 File Offset: 0x0000EC38
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00010A63 File Offset: 0x0000EC63
		public unsafe static Func<long, bool> IsDefinedInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00010A78 File Offset: 0x0000EC78
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00010AA3 File Offset: 0x0000ECA3
		public unsafe static Func<float, bool> IsDefinedSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00010AB8 File Offset: 0x0000ECB8
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00010AE3 File Offset: 0x0000ECE3
		public unsafe static Func<double, bool> IsDefinedDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_IsDefinedDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00010AF8 File Offset: 0x0000ECF8
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00010B23 File Offset: 0x0000ED23
		public unsafe static Func<T, T, T> UnsetFlag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_UnsetFlag, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_UnsetFlag, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00010B38 File Offset: 0x0000ED38
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00010B63 File Offset: 0x0000ED63
		public unsafe static Func<T, T, T> BitwiseOr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseOr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseOr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00010B78 File Offset: 0x0000ED78
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00010BA3 File Offset: 0x0000EDA3
		public unsafe static Func<T, T, T> BitwiseAnd
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseAnd, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseAnd, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00010BB8 File Offset: 0x0000EDB8
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00010BE3 File Offset: 0x0000EDE3
		public unsafe static Func<T, T, T> BitwiseExclusiveOr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseExclusiveOr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseExclusiveOr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00010BF8 File Offset: 0x0000EDF8
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00010C23 File Offset: 0x0000EE23
		public unsafe static Func<T, T> BitwiseNot
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseNot, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_BitwiseNot, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00010C38 File Offset: 0x0000EE38
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00010C63 File Offset: 0x0000EE63
		public unsafe static Func<T, T, bool> HasFlag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_HasFlag, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_HasFlag, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00010C78 File Offset: 0x0000EE78
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00010CA3 File Offset: 0x0000EEA3
		public unsafe static Func<T, ulong> ToUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, ulong>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00010CB8 File Offset: 0x0000EEB8
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00010CE3 File Offset: 0x0000EEE3
		public unsafe static Func<T, long> ToInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, long>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00010D23 File Offset: 0x0000EF23
		public unsafe static Func<T, uint> ToUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00010D38 File Offset: 0x0000EF38
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00010D63 File Offset: 0x0000EF63
		public unsafe static Func<T, int> ToInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00010D78 File Offset: 0x0000EF78
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00010DA3 File Offset: 0x0000EFA3
		public unsafe static Func<T, ushort> ToUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, ushort>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00010DB8 File Offset: 0x0000EFB8
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00010DE3 File Offset: 0x0000EFE3
		public unsafe static Func<T, short> ToInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, short>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00010E23 File Offset: 0x0000F023
		public unsafe static Func<T, byte> ToByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00010E38 File Offset: 0x0000F038
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00010E63 File Offset: 0x0000F063
		public unsafe static Func<T, sbyte> ToSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, sbyte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00010E78 File Offset: 0x0000F078
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00010EA3 File Offset: 0x0000F0A3
		public unsafe static Func<T, float> ToSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00010EB8 File Offset: 0x0000F0B8
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00010EE3 File Offset: 0x0000F0E3
		public unsafe static Func<T, double> ToDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, double>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_ToDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00010EF8 File Offset: 0x0000F0F8
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00010F23 File Offset: 0x0000F123
		public unsafe static Func<ulong, T> FromUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ulong, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00010F38 File Offset: 0x0000F138
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00010F63 File Offset: 0x0000F163
		public unsafe static Func<long, T> FromInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00010F78 File Offset: 0x0000F178
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00010FA3 File Offset: 0x0000F1A3
		public unsafe static Func<uint, T> FromUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<uint, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00010FB8 File Offset: 0x0000F1B8
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00010FE3 File Offset: 0x0000F1E3
		public unsafe static Func<int, T> FromInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00011023 File Offset: 0x0000F223
		public unsafe static Func<ushort, T> FromUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ushort, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00011038 File Offset: 0x0000F238
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00011063 File Offset: 0x0000F263
		public unsafe static Func<short, T> FromInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<short, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00011078 File Offset: 0x0000F278
		// (set) Token: 0x060003BE RID: 958 RVA: 0x000110A3 File Offset: 0x0000F2A3
		public unsafe static Func<byte, T> FromByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<byte, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003BF RID: 959 RVA: 0x000110B8 File Offset: 0x0000F2B8
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x000110E3 File Offset: 0x0000F2E3
		public unsafe static Func<sbyte, T> FromSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<sbyte, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000110F8 File Offset: 0x0000F2F8
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00011123 File Offset: 0x0000F323
		public unsafe static Func<float, T> FromSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00011138 File Offset: 0x0000F338
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00011163 File Offset: 0x0000F363
		public unsafe static Func<double, T> FromDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.NativeFieldInfoPtr_FromDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedSByte;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedByte;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedUInt16;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedInt16;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedUInt32;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedInt32;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedUInt64;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedInt64;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedSingle;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeFieldInfoPtr_IsDefinedDouble;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeFieldInfoPtr_UnsetFlag;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_BitwiseOr;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_BitwiseAnd;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_BitwiseExclusiveOr;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_BitwiseNot;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_HasFlag;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_ToUInt64;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_ToInt64;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_ToUInt32;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_ToInt32;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_ToUInt16;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_ToInt16;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_ToByte;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_ToSByte;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeFieldInfoPtr_ToSingle;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeFieldInfoPtr_ToDouble;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeFieldInfoPtr_FromUInt64;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeFieldInfoPtr_FromInt64;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeFieldInfoPtr_FromUInt32;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeFieldInfoPtr_FromInt32;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeFieldInfoPtr_FromUInt16;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeFieldInfoPtr_FromInt16;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeFieldInfoPtr_FromByte;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeFieldInfoPtr_FromSByte;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeFieldInfoPtr_FromSingle;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeFieldInfoPtr_FromDouble;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConvertTo_Private_Static_Func_2_T_Y_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConvertFrom_Private_Static_Func_2_Y_T_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_GenerateIsDefined_Private_Static_Func_2_Y_Boolean_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_GenerateHasFlag_Private_Static_Func_3_T_T_Boolean_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_BitwiseOperator_Private_Static_Func_3_T_T_T_ExpressionType_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_BitwiseUnaryOperator_Private_Static_Func_2_T_T_ExpressionType_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUnsetFlag_Private_Static_Func_3_T_T_T_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBitwiseOr_Private_Static_Func_3_T_T_T_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBitwiseAnd_Private_Static_Func_3_T_T_T_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBitwiseExclusiveOr_Private_Static_Func_3_T_T_T_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBitwiseNot_Private_Static_Func_2_T_T_0;

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("ForieroEngine.EnumUtilities.EnumCompiledCache`1/<>c__2`1")]
		[Serializable]
		public sealed class __c__2<Y> : Object where Y : new()
		{
			// Token: 0x060003C5 RID: 965 RVA: 0x00011178 File Offset: 0x0000F378
			[CallerCount(0)]
			public unsafe __c__2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumCompiledCache<T>.__c__2<Y>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumCompiledCache<T>.__c__2<Y>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C6 RID: 966 RVA: 0x000111C4 File Offset: 0x0000F3C4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__2()
			{
				Il2CppClassPointerStore<EnumCompiledCache<T>.__c__2<Y>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnumCompiledCache<T>>.NativeClassPtr, "<>c__2`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumCompiledCache<T>.__c__2<Y>>.NativeClassPtr);
				EnumCompiledCache<T>.__c__2<Y>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumCompiledCache<T>.__c__2<Y>>.NativeClassPtr, "<>9");
				EnumCompiledCache<T>.__c__2<Y>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumCompiledCache<T>.__c__2<Y>>.NativeClassPtr, 100663639);
			}

			// Token: 0x060003C7 RID: 967 RVA: 0x00004557 File Offset: 0x00002757
			public __c__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x00011264 File Offset: 0x0000F464
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x0001128F File Offset: 0x0000F48F
			public unsafe static EnumCompiledCache<T>.__c__2<Y> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EnumCompiledCache<T>.__c__2<Y>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumCompiledCache<T>.__c__2<Y>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EnumCompiledCache<T>.__c__2<Y>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000058 RID: 88
		private sealed class MethodInfoStoreGeneric_GenerateConvertTo_Private_Static_Func_2_T_Y_0
		{
			// Token: 0x04000271 RID: 625
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumCompiledCache<Y>.NativeMethodInfoPtr_GenerateConvertTo_Private_Static_Func_2_T_Y_0, Il2CppClassPointerStore<EnumCompiledCache<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)) }))));
		}

		// Token: 0x02000059 RID: 89
		private sealed class MethodInfoStoreGeneric_GenerateConvertFrom_Private_Static_Func_2_Y_T_0
		{
			// Token: 0x04000272 RID: 626
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumCompiledCache<Y>.NativeMethodInfoPtr_GenerateConvertFrom_Private_Static_Func_2_Y_T_0, Il2CppClassPointerStore<EnumCompiledCache<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005A RID: 90
		private sealed class MethodInfoStoreGeneric_GenerateIsDefined_Private_Static_Func_2_Y_Boolean_0
		{
			// Token: 0x04000273 RID: 627
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumCompiledCache<Y>.NativeMethodInfoPtr_GenerateIsDefined_Private_Static_Func_2_Y_Boolean_0, Il2CppClassPointerStore<EnumCompiledCache<Y>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Y>.NativeClassPtr)) }))));
		}
	}
}
