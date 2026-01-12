using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000049 RID: 73
	public static class Operators : Object
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x0001B1F0 File Offset: 0x000193F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969238, RefRangeEnd = 969239, XrefRangeStart = 969207, XrefRangeEnd = 969238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<Name, string> GetOperatorByName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_GetOperatorByName_Private_Static_Dictionary_2_Name_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<Name, string>>(intPtr3) : null;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001B238 File Offset: 0x00019438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 969239, XrefRangeEnd = 969243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Operators.OperatorInfo GetInfo(OperatorKind op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_GetInfo_Private_Static_OperatorInfo_OperatorKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Operators.OperatorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001B294 File Offset: 0x00019494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 969243, XrefRangeEnd = 969742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string OperatorOfMethodName(Name name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_OperatorOfMethodName_Public_Static_String_Name_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001B2E8 File Offset: 0x000194E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 969752, RefRangeEnd = 969755, XrefRangeStart = 969742, XrefRangeEnd = 969752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDisplayName(OperatorKind op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_GetDisplayName_Public_Static_String_OperatorKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001B338 File Offset: 0x00019538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969762, RefRangeEnd = 969763, XrefRangeStart = 969755, XrefRangeEnd = 969762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExpressionKind GetExpressionKind(OperatorKind op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_GetExpressionKind_Public_Static_ExpressionKind_OperatorKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001B38C File Offset: 0x0001958C
		// Note: this type is marked as 'beforefieldinit'.
		static Operators()
		{
			Il2CppClassPointerStore<Operators>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "Operators");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Operators>.NativeClassPtr);
			Operators.NativeFieldInfoPtr_s_operatorInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators>.NativeClassPtr, "s_operatorInfos");
			Operators.NativeFieldInfoPtr_s_operatorsByName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators>.NativeClassPtr, "s_operatorsByName");
			Operators.NativeMethodInfoPtr_GetOperatorByName_Private_Static_Dictionary_2_Name_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100663882);
			Operators.NativeMethodInfoPtr_GetInfo_Private_Static_OperatorInfo_OperatorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100663883);
			Operators.NativeMethodInfoPtr_OperatorOfMethodName_Public_Static_String_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100663884);
			Operators.NativeMethodInfoPtr_GetDisplayName_Public_Static_String_OperatorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100663885);
			Operators.NativeMethodInfoPtr_GetExpressionKind_Public_Static_ExpressionKind_OperatorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100663886);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000020F4 File Offset: 0x000002F4
		public Operators(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0001B448 File Offset: 0x00019648
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0001B473 File Offset: 0x00019673
		public unsafe static Il2CppReferenceArray<Operators.OperatorInfo> s_operatorInfos
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Operators.NativeFieldInfoPtr_s_operatorInfos, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Operators.OperatorInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Operators.NativeFieldInfoPtr_s_operatorInfos, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0001B488 File Offset: 0x00019688
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x0001B4B3 File Offset: 0x000196B3
		public unsafe static Dictionary<Name, string> s_operatorsByName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Operators.NativeFieldInfoPtr_s_operatorsByName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Name, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Operators.NativeFieldInfoPtr_s_operatorsByName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeFieldInfoPtr_s_operatorInfos;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeFieldInfoPtr_s_operatorsByName;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_GetOperatorByName_Private_Static_Dictionary_2_Name_String_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_GetInfo_Private_Static_OperatorInfo_OperatorKind_0;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr_OperatorOfMethodName_Public_Static_String_Name_0;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplayName_Public_Static_String_OperatorKind_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_GetExpressionKind_Public_Static_ExpressionKind_OperatorKind_0;

		// Token: 0x0200004A RID: 74
		public sealed class OperatorInfo : Object
		{
			// Token: 0x06000406 RID: 1030 RVA: 0x0001B4C8 File Offset: 0x000196C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 969206, XrefRangeEnd = 969207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OperatorInfo(TokenKind kind, PredefinedName pn, ExpressionKind e)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref kind;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pn;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.OperatorInfo.NativeMethodInfoPtr__ctor_Public_Void_TokenKind_PredefinedName_ExpressionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000407 RID: 1031 RVA: 0x0001B54C File Offset: 0x0001974C
			// Note: this type is marked as 'beforefieldinit'.
			static OperatorInfo()
			{
				Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Operators>.NativeClassPtr, "OperatorInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr);
				Operators.OperatorInfo.NativeFieldInfoPtr_TokenKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr, "TokenKind");
				Operators.OperatorInfo.NativeFieldInfoPtr_MethodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr, "MethodName");
				Operators.OperatorInfo.NativeFieldInfoPtr_ExpressionKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr, "ExpressionKind");
				Operators.OperatorInfo.NativeMethodInfoPtr__ctor_Public_Void_TokenKind_PredefinedName_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators.OperatorInfo>.NativeClassPtr, 100663888);
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x000020F4 File Offset: 0x000002F4
			public OperatorInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x06000409 RID: 1033 RVA: 0x0001B5C8 File Offset: 0x000197C8
			// (set) Token: 0x0600040A RID: 1034 RVA: 0x0001B5F0 File Offset: 0x000197F0
			public unsafe TokenKind TokenKind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operators.OperatorInfo.NativeFieldInfoPtr_TokenKind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operators.OperatorInfo.NativeFieldInfoPtr_TokenKind)) = value;
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001B614 File Offset: 0x00019814
			// (set) Token: 0x0600040C RID: 1036 RVA: 0x0001B63C File Offset: 0x0001983C
			public unsafe PredefinedName MethodName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operators.OperatorInfo.NativeFieldInfoPtr_MethodName);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operators.OperatorInfo.NativeFieldInfoPtr_MethodName)) = value;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x0600040D RID: 1037 RVA: 0x0001B660 File Offset: 0x00019860
			// (set) Token: 0x0600040E RID: 1038 RVA: 0x0001B688 File Offset: 0x00019888
			public unsafe ExpressionKind ExpressionKind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operators.OperatorInfo.NativeFieldInfoPtr_ExpressionKind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operators.OperatorInfo.NativeFieldInfoPtr_ExpressionKind)) = value;
				}
			}

			// Token: 0x0400045F RID: 1119
			private static readonly IntPtr NativeFieldInfoPtr_TokenKind;

			// Token: 0x04000460 RID: 1120
			private static readonly IntPtr NativeFieldInfoPtr_MethodName;

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeFieldInfoPtr_ExpressionKind;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TokenKind_PredefinedName_ExpressionKind_0;
		}
	}
}
